# 🇮🇳 KannadaAI — ಕನ್ನಡ AI(ಕೃತಕ ಬುದ್ದಿಮತ್ತೆ) ಸಹಾಯಕ

<div align="center">

![KannadaAI Banner](docs/banner.png)

**An open-source AI Assistant that truly speaks Kannada — every dialect, every accent, every region of Karnataka.**

[![License](https://img.shields.io/badge/License-Apache_2.0-blue.svg)](LICENSE)
[![HuggingFace](https://img.shields.io/badge/🤗-HuggingFace-yellow)](https://huggingface.co/kannadaai)
[![Discord](https://img.shields.io/badge/Discord-Join_Community-7289DA)](https://discord.gg/kannadaai)
[![Contributions Welcome](https://img.shields.io/badge/contributions-welcome-brightgreen.svg)](CONTRIBUTING.md)

[English](#english) | [ಕನ್ನಡ](#kannada)

</div>

---

## English

### 🎯 Why KannadaAI?

Existing AI assistants like Gemini, ChatGPT, and others are trained primarily on **standard literary Kannada (ಶಿಷ್ಟ ಕನ್ನಡ)**. This means:

- ❌ They fail to understand **North Karnataka's Urdu-influenced dialect**
- ❌ They struggle with **Coastal Karnataka's Tulu-influenced speech**
- ❌ They misunderstand **Bengaluru's Kannada-English code-switching**
- ❌ They produce unnatural responses that don't sound like how people actually speak
- ❌ They miss regional idioms, proverbs, and cultural references

**KannadaAI is built to fix all of that.** This project is 100% open source, community-driven, and free.

### 🗺️ Dialects Supported (Roadmap)

| Region | Dialect | Status |
|--------|---------|--------|
| ಮೈಸೂರು / Old Mysore | Standard Kannada | 🔄 In Progress |
| ಉತ್ತರ ಕರ್ನಾಟಕ | North Karnataka (Dharwad, Hubli, Belagavi) | 📋 Planned |
| ಕರಾವಳಿ | Coastal Karnataka (Mangaluru, Udupi) | 📋 Planned |
| ಬೆಂಗಳೂರು | Urban Bengaluru (Code-switched) | 📋 Planned |
| ಕೊಡಗು | Kodava dialect | 📋 Planned |
| ಗಡಿ ಕನ್ನಡ | Border dialects (Andhra, Maharashtra, Goa) | 📋 Planned |

### 🏗️ Architecture

```
User Voice Input
      ↓
[ASR Module]  ← Fine-tuned IndicWhisper / Whisper
      ↓
[Dialect Classifier]  ← Identifies regional accent
      ↓
[LLM Core]  ← Fine-tuned Llama 3 / Mistral on Kannada corpus
      ↓
[TTS Module]  ← Vakyansh / Coqui TTS with regional voices
      ↓
Natural Kannada Voice Response
```

### 📁 Project Structure

```
kannada-ai/
├── asr/               # Automatic Speech Recognition pipeline
│   ├── train.py       # Fine-tune Whisper on Kannada dialects
│   ├── infer.py       # Run inference
│   └── evaluate.py    # WER evaluation per dialect
├── llm/               # Language Model fine-tuning
│   ├── pretrain.py    # Continual pretraining on Kannada corpus
│   ├── finetune.py    # Instruction tuning with LoRA/QLoRA
│   └── evaluate.py    # Benchmark evaluation
├── tts/               # Text-to-Speech
│   ├── train.py       # Fine-tune TTS per dialect voice
│   └── infer.py       # Generate speech
├── api/               # FastAPI backend
│   ├── main.py        # Main API entrypoint
│   └── routes/        # API route handlers
├── ui/                # Web interface
│   ├── index.html     # Data collection + demo UI
│   └── assets/
├── data/              # Data utilities
│   ├── scripts/       # Scraping, cleaning, formatting scripts
│   ├── dialect_taxonomy.json  # Canonical dialect definitions
│   └── samples/       # Example audio/text samples
├── models/            # Model configs and checkpoints (gitignored)
├── notebooks/         # Jupyter notebooks for exploration
├── docs/              # Documentation
├── scripts/           # Utility scripts
└── .github/           # GitHub Actions, templates
```

### 🚀 Quick Start

#### Prerequisites
- Python 3.11+
- `git`
- GPU recommended (but not required for inference)

#### Installation

```bash
git clone https://github.com/YOUR_ORG/kannada-ai.git
cd kannada-ai

# Create virtual environment
python -m venv .venv
source .venv/bin/activate      # Linux/Mac
.venv\Scripts\activate         # Windows

# Install dependencies
pip install -r requirements.txt
```

#### Run the Demo (Web Interface)

```bash
# Open ui/index.html in your browser — no server needed!
```

#### Run ASR Inference

```bash
python asr/infer.py --audio path/to/audio.wav --dialect north_karnataka
```

### 🤝 How to Contribute

We need contributors in many areas — **you don't have to be an ML engineer!**

| Skill | How you can help |
|-------|-----------------|
| 🎙️ Native Kannada speaker | Record dialect audio, validate transcriptions |
| 🐍 Python / ML | Fine-tune models, build pipelines |
| 🌐 Web Dev | Improve the UI, build mobile app |
| 📝 Linguist | Annotate dialects, create word lists |
| 🧪 Testing | Test with native speakers, report errors |
| 📣 Community | Spread the word, organize recording drives |

**→ See [CONTRIBUTING.md](CONTRIBUTING.md) to get started.**

### 📊 Dataset

We are building the **KannadaVoice Dataset** — the first dialect-tagged Kannada speech corpus.

- 🎯 Goal: **1000+ hours** of dialect-tagged audio
- 📦 Current: Bootstrap phase (collecting)
- 🔗 Contribute via the [Data Collection Tool](ui/index.html)
- 📥 Download at: [HuggingFace Datasets](https://huggingface.co/datasets/kannadaai/kannadavoice)

### 🙏 Acknowledgements

- [AI4Bharat](https://ai4bharat.org) — IndicWhisper, IndicBERT, IndicCorp
- [Mozilla Common Voice](https://commonvoice.mozilla.org/kn) — Kannada voice collection
- [Bhashini (MeitY)](https://bhashini.gov.in) — Government NLP initiative
- [Open-Speech-EkStep](https://github.com/Open-Speech-EkStep) — Vakyansh TTS

### 📄 License

Apache License 2.0 — See [LICENSE](LICENSE)

---

## ಕನ್ನಡ

### 🎯 KannadaAI ಏಕೆ?

ಇಂದಿನ AI ಸಹಾಯಕಗಳು (Gemini, ChatGPT) ಕೇವಲ **ಪುಸ್ತಕ ಕನ್ನಡ**ದಲ್ಲಿ ಅಥವ **ಭಾಷಾಂತರ** ಪದಗಳಲ್ಲಿ ಮಾತ್ರ ಚೆನ್ನಾಗಿ ಕೆಲಸ ಮಾಡುತ್ತವೆ. ಆದರೆ ಕರ್ನಾಟಕದ ವಿವಿಧ ಭಾಗಗಳಲ್ಲಿ(ಉತ್ತರ ಕರ್ನಾಟಕ, ಕರಾವಳಿ, ಕೊಡಗು, ಬೆಂಗಳೂರು, ಗಡಿಭಾಗಗಳು) ಜನರು ಮಾತನಾಡುವ ರೀತಿಯೇ ಬೇರೆ.

**KannadaAI** ಎಲ್ಲಾ ಭಾಗಗಳ ಕನ್ನಡಿಗರ ಮಾತನ್ನು ಅರ್ಥ ಮಾಡಿಕೊಳ್ಳುವ ಒಂದು ತೆರೆದ ಮೂಲ (open source) AI ಸಹಾಯಕ.

### ✊ ನೀವು ಹೇಗೆ ಸಹಾಯ ಮಾಡಬಹುದು?

- 🎙️ ನಿಮ್ಮ ಸ್ಥಳೀಯ ಕನ್ನಡದಲ್ಲಿ ತರಬೇತಿ ಧ್ವನಿ ದಾಖಲಿಸಿ
- ✅ ಬೇರೆಯವರ ಧ್ವನಿ ದಾಖಲೆಗಳನ್ನು ಪರಿಶೀಲಿಸಿ
- 💬 ಸ್ಥಳೀಯ ಪದ, ನುಡಿಗಟ್ಟು ಮತ್ತು ಗಾದೆ ಮಾತುಗಳನ್ನು ಶೇರ್ ಮಾಡಿ
- 🌟 ಈ ಯೋಜನೆಯನ್ನು ಮತ್ತಷ್ಟು ಜನರಿಗೆ ತಿಳಿಸಿ

**👉 [ಡೇಟಾ ಸಂಗ್ರಹ ಸಾಧನ](ui/index.html) — ಇಲ್ಲಿ ಭಾಷಣ ದಾಖಲಿಸಿ!**
