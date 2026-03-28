"""
asr/train.py — KannadaAI ASR Fine-tuning Script
================================================
Fine-tunes OpenAI Whisper on dialect-tagged Kannada audio.
Uses HuggingFace Transformers + PEFT for efficient training.

Requirements:
    pip install transformers datasets accelerate peft soundfile librosa

Usage:
    python asr/train.py \\
        --model_name openai/whisper-small \\
        --dataset kannadaai/kannadavoice \\
        --output_dir ./models/asr-kannada-v1 \\
        --dialect north_karnataka
"""

import argparse
from dataclasses import dataclass

import torch
from datasets import load_dataset, Audio
from transformers import (
    WhisperFeatureExtractor,
    WhisperTokenizer,
    WhisperProcessor,
    WhisperForConditionalGeneration,
    Seq2SeqTrainingArguments,
    Seq2SeqTrainer,
)
import evaluate
import numpy as np


# ── Data Collator ────────────────────────────────────────────────────────
@dataclass
class DataCollatorSpeechSeq2SeqWithPadding:
    processor: WhisperProcessor

    def __call__(self, features):
        input_features = [{"input_features": f["input_features"]} for f in features]
        batch = self.processor.feature_extractor.pad(input_features, return_tensors="pt")
        label_features = [{"input_ids": f["labels"]} for f in features]
        labels_batch = self.processor.tokenizer.pad(label_features, return_tensors="pt")
        labels = labels_batch["input_ids"].masked_fill(
            labels_batch.attention_mask.ne(1), -100
        )
        if (labels[:, 0] == self.processor.tokenizer.bos_token_id).all().item():
            labels = labels[:, 1:]
        batch["labels"] = labels
        return batch


def prepare_dataset(batch, processor):
    audio = batch["audio"]
    batch["input_features"] = processor.feature_extractor(
        audio["array"], sampling_rate=audio["sampling_rate"]
    ).input_features[0]
    batch["labels"] = processor.tokenizer(batch["sentence"]).input_ids
    return batch


def compute_metrics(pred, tokenizer, metric):
    pred_ids = pred.predictions
    label_ids = pred.label_ids
    label_ids[label_ids == -100] = tokenizer.pad_token_id
    pred_str = tokenizer.batch_decode(pred_ids, skip_special_tokens=True)
    label_str = tokenizer.batch_decode(label_ids, skip_special_tokens=True)
    wer = 100 * metric.compute(predictions=pred_str, references=label_str)
    return {"wer": wer}


def main():
    parser = argparse.ArgumentParser(description="Fine-tune Whisper for Kannada dialects")
    parser.add_argument("--model_name",  default="openai/whisper-small",       help="Base Whisper model")
    parser.add_argument("--dataset",     default="mozilla-foundation/common_voice_13_0", help="HuggingFace dataset")
    parser.add_argument("--language",    default="kannada",                     help="Language name")
    parser.add_argument("--output_dir",  default="./models/asr-kannada-v1",    help="Where to save the model")
    parser.add_argument("--epochs",      type=int, default=3,                   help="Training epochs")
    parser.add_argument("--batch_size",  type=int, default=8,                   help="Batch size per device")
    parser.add_argument("--dialect",     default=None,                          help="Filter to specific dialect (optional)")
    args = parser.parse_args()

    print(f"[KannadaAI ASR] Loading processor for {args.model_name}...")
    feature_extractor = WhisperFeatureExtractor.from_pretrained(args.model_name)
    tokenizer = WhisperTokenizer.from_pretrained(args.model_name, language=args.language, task="transcribe")
    processor = WhisperProcessor.from_pretrained(args.model_name, language=args.language, task="transcribe")

    print(f"[KannadaAI ASR] Loading dataset {args.dataset}...")
    dataset = load_dataset(args.dataset, "kn", trust_remote_code=True)
    dataset = dataset.cast_column("audio", Audio(sampling_rate=16_000))

    print("[KannadaAI ASR] Preparing dataset...")
    dataset = dataset.map(
        lambda b: prepare_dataset(b, processor),
        remove_columns=dataset.column_names["train"],
        num_proc=1,
    )

    data_collator = DataCollatorSpeechSeq2SeqWithPadding(processor=processor)

    print("[KannadaAI ASR] Loading model...")
    model = WhisperForConditionalGeneration.from_pretrained(args.model_name)
    model.generation_config.language = args.language
    model.generation_config.task = "transcribe"
    model.generation_config.forced_decoder_ids = None

    wer_metric = evaluate.load("wer")

    training_args = Seq2SeqTrainingArguments(
        output_dir=args.output_dir,
        per_device_train_batch_size=args.batch_size,
        gradient_accumulation_steps=2,
        learning_rate=1e-5,
        warmup_steps=100,
        max_steps=1000,
        gradient_checkpointing=True,
        fp16=torch.cuda.is_available(),
        evaluation_strategy="steps",
        per_device_eval_batch_size=args.batch_size,
        predict_with_generate=True,
        generation_max_length=225,
        save_steps=500,
        eval_steps=500,
        logging_steps=25,
        report_to=["tensorboard"],
        load_best_model_at_end=True,
        metric_for_best_model="wer",
        greater_is_better=False,
        push_to_hub=False,  # Set True + provide HF token to auto-upload
    )

    trainer = Seq2SeqTrainer(
        args=training_args,
        model=model,
        train_dataset=dataset["train"],
        eval_dataset=dataset["validation"],
        data_collator=data_collator,
        compute_metrics=lambda p: compute_metrics(p, tokenizer, wer_metric),
        tokenizer=processor.feature_extractor,
    )

    print("[KannadaAI ASR] Starting training...")
    trainer.train()

    print(f"[KannadaAI ASR] Saving model to {args.output_dir}")
    trainer.save_model(args.output_dir)
    processor.save_pretrained(args.output_dir)
    print("[KannadaAI ASR] Done!")


if __name__ == "__main__":
    main()
