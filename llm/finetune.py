"""
llm/finetune.py - KannadaAI LLM QLoRA Fine-tuning
===================================================
Fine-tunes Llama 3 or Mistral on Kannada instruction data using QLoRA.

Hardware target: RTX 4060 laptop (8GB VRAM) with fp16 enabled.
Mistral 7B and Llama 3 8B both run comfortably in 4-bit quantization.

Usage:
    python llm/finetune.py
    python llm/finetune.py --base_model mistralai/Mistral-7B-Instruct-v0.2
    python llm/finetune.py --base_model meta-llama/Meta-Llama-3-8B-Instruct

Requirements:
    pip install transformers peft trl bitsandbytes accelerate datasets
"""

import argparse
import torch
from datasets import load_dataset, Dataset
from transformers import (
    AutoModelForCausalLM,
    AutoTokenizer,
    BitsAndBytesConfig,
    TrainingArguments,
)
from peft import LoraConfig, TaskType
from trl import SFTTrainer


# Dialect-specific system prompts
DIALECT_PROMPTS = {
    "mysuru":            "You are a helpful Kannada assistant. Respond in standard Mysuru-style Kannada.",
    "north_karnataka":   "You are a helpful Kannada assistant. Respond in North Karnataka dialect.",
    "coastal_karnataka": "You are a helpful Kannada assistant. Respond in Coastal Karnataka dialect.",
    "bengaluru_urban":   "You are a helpful assistant. Mix Kannada and English naturally like a Bengaluru speaker.",
}


def format_instruction(sample, dialect_id="mysuru"):
    system = DIALECT_PROMPTS.get(dialect_id, DIALECT_PROMPTS["mysuru"])
    instruction = sample.get("instruction", "")
    response    = sample.get("output", "")
    return "[SYSTEM] " + system + "\n[USER] " + instruction + "\n[ASSISTANT] " + response


def get_fallback_dataset():
    return Dataset.from_dict({
        "instruction": [
            "Ninavu yaaru?",
            "Karnataka rajdhani yaavudu?",
            "Kannada heluvavaru eshtu manushyaru idare?",
        ],
        "output": [
            "Nanna hesaru KannadaAI. Nanu Karnataka jana gagi teyarisi da AI sahayaka.",
            "Karnataka rajdhani Bengaluru.",
            "Prapaanchada gala sumaaru 66 million manushyaru Kannada matanadadutahre.",
        ],
    })


def main():
    parser = argparse.ArgumentParser(description="KannadaAI QLoRA fine-tuner")
    parser.add_argument("--base_model",
        default="mistralai/Mistral-7B-Instruct-v0.2",
        help="HuggingFace base model ID")
    parser.add_argument("--dataset",
        default="kannadaai/kannada-instructions",
        help="HuggingFace dataset ID (leave default to use fallback demo data)")
    parser.add_argument("--output_dir",  default="./models/llm-kannada-v1")
    parser.add_argument("--dialect",     default="mysuru")
    parser.add_argument("--epochs",      type=int, default=3)
    parser.add_argument("--max_steps",   type=int, default=500)
    parser.add_argument("--batch_size",  type=int, default=2)
    args = parser.parse_args()

    # RTX 4060 has 8GB VRAM — 4-bit quant fits Mistral 7B / Llama 3 8B comfortably
    bnb_config = BitsAndBytesConfig(
        load_in_4bit=True,
        bnb_4bit_quant_type="nf4",
        bnb_4bit_compute_dtype=torch.float16,   # fp16 — best for RTX 4060
        bnb_4bit_use_double_quant=True,
    )

    print(f"[LLM] CUDA available: {torch.cuda.is_available()}")
    if torch.cuda.is_available():
        print(f"[LLM] GPU: {torch.cuda.get_device_name(0)}")
        print(f"[LLM] VRAM: {torch.cuda.get_device_properties(0).total_memory / 1e9:.1f} GB")

    print(f"[LLM] Loading base model: {args.base_model}")
    model = AutoModelForCausalLM.from_pretrained(
        args.base_model,
        quantization_config=bnb_config,
        device_map="auto",
        trust_remote_code=True,
    )
    tokenizer = AutoTokenizer.from_pretrained(args.base_model, trust_remote_code=True)
    tokenizer.pad_token = tokenizer.eos_token

    # LoRA: only trains ~0.3% of params, saves VRAM
    lora_config = LoraConfig(
        task_type=TaskType.CAUSAL_LM,
        r=16,
        lora_alpha=32,
        target_modules=["q_proj", "v_proj", "k_proj", "o_proj"],
        lora_dropout=0.05,
        bias="none",
    )

    print(f"[LLM] Loading dataset: {args.dataset}")
    try:
        dataset = load_dataset(args.dataset, split="train")
    except Exception:
        print("[LLM] Dataset not found — using fallback demo dataset.")
        dataset = get_fallback_dataset()

    formatted = dataset.map(lambda s: {"text": format_instruction(s, args.dialect)})

    training_args = TrainingArguments(
        output_dir=args.output_dir,
        num_train_epochs=args.epochs,
        max_steps=args.max_steps,
        per_device_train_batch_size=args.batch_size,
        gradient_accumulation_steps=4,       # effective batch = 8
        learning_rate=2e-4,
        fp16=torch.cuda.is_available(),      # True on RTX 4060
        logging_steps=10,
        save_steps=100,
        warmup_ratio=0.05,
        group_by_length=True,
        report_to="none",
        optim="paged_adamw_8bit",            # memory-efficient optimizer
    )

    trainer = SFTTrainer(
        model=model,
        train_dataset=formatted,
        peft_config=lora_config,
        dataset_text_field="text",
        max_seq_length=512,
        tokenizer=tokenizer,
        args=training_args,
    )

    print("[LLM] Starting QLoRA fine-tuning...")
    trainer.train()
    trainer.save_model(args.output_dir)
    tokenizer.save_pretrained(args.output_dir)
    print(f"[LLM] Done! Model saved to {args.output_dir}")
    print("[LLM] To run locally with Ollama:")
    print(f"       ollama create kannadaai -f {args.output_dir}/Modelfile")


if __name__ == "__main__":
    main()
