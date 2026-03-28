# Contributing to KannadaAI

ಧನ್ಯವಾದಗಳು! / Thank you for contributing to KannadaAI! 🙏

Everyone is welcome — native speakers, ML engineers, linguists, students, and enthusiasts.

---

## Ways to Contribute

### 1. 🎙️ Voice Data Collection (Most Needed!)

The most valuable thing you can do is **record your voice** reading Kannada sentences in your natural regional dialect.

**How to record:**
1. Open `ui/index.html` in your browser
2. Select your region/dialect
3. Read the displayed sentences aloud naturally
4. Submit — your recording will be added to the dataset

**Guidelines:**
- Use a quiet environment
- Speak naturally — don't try to sound "formal"
- English-Kannada code-switching is welcome (record how you actually speak!)
- Minimum 20 sentences per session

---

### 2. 🐍 Code Contributions

#### Setup

```bash
git clone https://github.com/YOUR_ORG/kannada-ai.git
cd kannada-ai
python -m venv .venv
.venv\Scripts\activate   # Windows
source .venv/bin/activate # Mac/Linux
pip install -r requirements.txt
pip install -r requirements-dev.txt
```

#### Workflow

1. Check [open issues](https://github.com/YOUR_ORG/kannada-ai/issues)
2. Comment on an issue to claim it
3. Create a branch: `git checkout -b feature/your-feature`
4. Make changes, write tests if applicable
5. Submit a Pull Request

#### Code Style
- Follow PEP 8 (use `black` for formatting)
- Add docstrings to all functions
- Use type hints

---

### 3. 📝 Linguistic Contributions

Even without coding skills, linguists can:
- Add entries to `data/dialect_word_lists/`
- Review and correct ASR transcriptions
- Create dialect-specific evaluation sentences
- Translate project docs to Kannada

---

### 4. 🧪 Testing & Feedback

- Try the demo and report errors via [GitHub Issues](https://github.com/YOUR_ORG/kannada-ai/issues)
- Test with different age groups and regions
- Use the bug report template

---

## Issue Labels

| Label | Meaning |
|-------|---------|
| `good first issue` | Beginner-friendly tasks |
| `data-collection` | Related to dataset gathering |
| `asr` | Speech recognition tasks |
| `llm` | Language model tasks |
| `tts` | Text-to-speech tasks |
| `ui` | Web interface tasks |
| `documentation` | Docs improvements |
| `help wanted` | We need contributors! |

---

## Community Guidelines

- Be respectful and inclusive
- All Kannada dialects are equally valid and important
- No dialect is "incorrect" or "inferior"
- See [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md)

---

## Getting Help

- 💬 Join our [Discord](https://discord.gg/kannadaai)
- 📧 Email: kannadaai@protonmail.com
- 🐦 Twitter/X: @KannadaAI_OS
