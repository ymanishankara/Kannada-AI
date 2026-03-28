# KannadaAI — Getting Started Guide

> **Tailored for:** .NET / C# developers with limited Python experience  
> **Your hardware:** i7-13700H · 32GB RAM · RTX 4060 Laptop (8GB VRAM) — this is excellent for local AI development!

---

## What You'll Be Doing

As the project owner, your primary role will be:

| Your Strength | Your Role |
|---|---|
| ✅ C# / ASP.NET Core | Build and maintain the backend API |
| ✅ System design | Architecture decisions, API contracts |
| 📦 Python (via scripts) | Run training scripts — think of them like CLI tools |
| 👥 Community | Lead the open source community |

The Python ML parts are **isolated scripts** — you run them from the command line like any other tool. You don't need to modify them to build features.

---

## Step 1: Install Prerequisites

### Must Have

```powershell
# 1. .NET 8 SDK (you likely already have this)
winget install Microsoft.DotNet.SDK.8

# 2. Python 3.11 (for ML scripts)
winget install Python.Python.3.11

# 3. Ollama — runs Llama 3 locally via REST API (NO Python needed!)
winget install Ollama.Ollama
# Or download from: https://ollama.com/download/windows
```

### GPU Setup for RTX 4060 (One-time)

```powershell
# Install CUDA Toolkit 12.1 (for PyTorch GPU support)
# Download from: https://developer.nvidia.com/cuda-12-1-0-download-archive
# Choose: Windows -> x86_64 -> exe (local)
```

---

## Step 2: Clone & Set Up

```powershell
git clone https://github.com/YOUR_ORG/kannada-ai.git
cd kannada-ai
```

### Set up Python environment (one-time)

```powershell
python -m venv .venv
.venv\Scripts\Activate.ps1

# Install ML dependencies
pip install torch torchvision torchaudio --index-url https://download.pytorch.org/whl/cu121
pip install -r requirements.txt
```

> 💡 **Why CUDA 12.1?** This matches the PyTorch build that supports RTX 40-series cards.

---

## Step 3: Start the API (Your Home Turf)

```powershell
# Start Ollama + download Llama 3 model (~5GB, one-time)
ollama pull llama3
ollama serve   # Starts REST server at http://localhost:11434

# In a new terminal — run the .NET API
cd api
dotnet run
# API available at: http://localhost:5050
# Swagger UI at:    http://localhost:5050/swagger
```

---

## Step 4: Test the API

Open `http://localhost:5050/swagger` in your browser.

### Quick test with curl / PowerShell:

```powershell
# List dialects
Invoke-RestMethod http://localhost:5050/api/dialects

# Chat with the Kannada AI
$body = @{ message = "ನಿಮ್ಮ ಹೆಸರೇನು?"; dialectId = "north_karnataka" } | ConvertTo-Json
Invoke-RestMethod -Method POST -Uri http://localhost:5050/api/chat -Body $body -ContentType "application/json"
```

---

## Step 5: Open the Data Collection UI

Simply open `ui/index.html` in your browser. No server required.

You can start collecting voice recordings immediately and downloading the `.webm` files locally.

---

## Step 6: Run ASR (Optional, once Python is set up)

```powershell
# Transcribe a test audio file
.venv\Scripts\Activate.ps1
python asr\infer.py --audio path\to\test.wav --dialect north_karnataka

# Output:
# {"transcript": "ಏನ್ ಮಾಡ್ತೀಯಾ?", "dialect": "north_karnataka", "confidence": 0.87, "duration": 2.1}
```

> On first run, Whisper downloads its model weights (~244MB for `small`, ~769MB for `medium`).  
> Your RTX 4060 will make it significantly faster using CUDA.

---

## Step 7: Fine-tune the LLM (Advanced, later phase)

Once you've collected enough data:

```powershell
.venv\Scripts\Activate.ps1
python llm\finetune.py --dialect north_karnataka --max_steps 200
# Your RTX 4060 will auto-detect and use fp16 acceleration
# Estimated time: ~30-60 mins for 200 steps on Mistral 7B
```

---

## Your .NET Development Workflow

### Project structure you'll work in daily

```
api/
├── Controllers/          ← Add new endpoints here (you know this!)
│   ├── ChatController.cs
│   └── RecordingsController.cs
├── Services/             ← Business logic
│   ├── OllamaService.cs  ← Calls Ollama REST API (just HttpClient)
│   ├── AsrBridgeService.cs   ← Calls Python as subprocess
│   └── TtsBridgeService.cs   ← Calls Python as subprocess
├── Models/               ← DTOs and domain models
└── Program.cs            ← Service registration
```

### To add a new API feature:
1. Add a model to `Models/KannadaModels.cs`
2. Add a service to `Services/`
3. Add a controller to `Controllers/`
4. Register the service in `Program.cs`

This is standard ASP.NET Core — nothing unusual here.

---

## Interaction Between C# and Python

The Python ML scripts are called using `System.Diagnostics.Process` — exactly like running a command from PowerShell, but from C#:

```
User HTTP Request
      ↓
ASP.NET Core Controller (C#)
      ↓
AsrBridgeService.TranscribeAsync()   ← C#
      ↓
Process.Start("python asr/infer.py --audio ...")  ← System call
      ↓
asr/infer.py runs, prints JSON to stdout
      ↓
C# reads stdout → parses JSON → returns to client
```

You **never need to write Python** for this interaction — it's just a subprocess call.

---

## Useful Resources for You

| Resource | Why |
|---|---|
| [Ollama REST API docs](https://github.com/ollama/ollama/blob/main/docs/api.md) | Understand the LLM calls from C# |
| [HuggingFace Whisper Kannada](https://huggingface.co/openai/whisper-medium) | The ASR model |
| [AI4Bharat](https://ai4bharat.org) | Best Indic language resources |
| [Mozilla Common Voice Kannada](https://commonvoice.mozilla.org/kn) | Where to send community to record |

---

## Roadmap: What to Build First

```
Week 1-2:   ✅ Project scaffold (done!)
             → Get Ollama running + test the chat API
             → Share ui/index.html with Kannada-speaking friends to collect data

Week 3-4:   → Add user session tracking to the API
             → Add a /api/recordings/bulk-download endpoint (zip file)
             → Set up GitHub repository publicly

Month 2:    → Run ASR fine-tuning on collected recordings
             → Create HuggingFace dataset from collected recordings

Month 3+:   → Fine-tune LLM
             → Build a proper web front-end (Next.js or Blazor!)
```
