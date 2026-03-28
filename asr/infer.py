"""
asr/infer.py — KannadaAI ASR Inference Script
==============================================
Called by the C# AsrBridgeService as a subprocess.
Outputs JSON to stdout so C# can parse it easily.

Usage:
    python asr/infer.py --audio path/to/audio.wav --dialect north_karnataka --format json

Dependencies:
    pip install openai-whisper torch
"""

import argparse
import json
import sys
import time
import os

def load_model(model_size: str = "small"):
    """
    Load Whisper model. On first run it downloads the weights (~244MB for 'small').
    For better Kannada accuracy, use 'medium' or 'large-v3'.
    For a fine-tuned KannadaAI ASR model, replace this with:
        from transformers import WhisperForConditionalGeneration, WhisperProcessor
        model = WhisperForConditionalGeneration.from_pretrained("kannadaai/whisper-kannada-dialects")
    """
    import whisper
    return whisper.load_model(model_size)


def transcribe(audio_path: str, dialect_id: str, model_size: str = "small") -> dict:
    """Transcribe audio file and return structured result."""
    if not os.path.exists(audio_path):
        raise FileNotFoundError(f"Audio file not found: {audio_path}")

    model = load_model(model_size)

    start = time.time()
    # Force Kannada language; Whisper supports it natively
    result = model.transcribe(
        audio_path,
        language="kn",          # Kannada ISO code
        task="transcribe",
        fp16=False,             # Set True if you have a CUDA GPU
        verbose=False,
    )
    elapsed = time.time() - start

    # Estimate confidence from average log-probability
    segments = result.get("segments", [])
    if segments:
        avg_logprob = sum(s.get("avg_logprob", -1.0) for s in segments) / len(segments)
        # Convert log-prob to 0-1 range (rough heuristic)
        confidence = min(1.0, max(0.0, 1.0 + avg_logprob / 4.0))
    else:
        confidence = 0.0

    # Get audio duration
    try:
        import torchaudio
        waveform, sample_rate = torchaudio.load(audio_path)
        duration_sec = waveform.shape[1] / sample_rate
    except Exception:
        duration_sec = elapsed  # fallback

    return {
        "transcript": result["text"].strip(),
        "dialect": dialect_id,
        "confidence": round(confidence, 3),
        "duration": round(duration_sec, 2),
        "model": model_size,
    }


def main():
    parser = argparse.ArgumentParser(description="KannadaAI ASR inference")
    parser.add_argument("--audio",   required=True,            help="Path to audio file (WAV/WebM/MP3)")
    parser.add_argument("--dialect", default="auto",           help="Dialect region ID (e.g. north_karnataka)")
    parser.add_argument("--model",   default="small",          help="Whisper model size: tiny/base/small/medium/large")
    parser.add_argument("--format",  default="json",           help="Output format: json or text")
    args = parser.parse_args()

    try:
        result = transcribe(args.audio, args.dialect, args.model)

        if args.format == "json":
            print(json.dumps(result, ensure_ascii=False))
        else:
            print(result["transcript"])

    except FileNotFoundError as e:
        error = {"error": str(e), "transcript": "", "dialect": args.dialect, "confidence": 0.0, "duration": 0.0}
        print(json.dumps(error, ensure_ascii=False), file=sys.stderr)
        sys.exit(1)
    except Exception as e:
        error = {"error": f"ASR failed: {str(e)}", "transcript": "", "dialect": args.dialect, "confidence": 0.0, "duration": 0.0}
        print(json.dumps(error, ensure_ascii=False), file=sys.stderr)
        sys.exit(1)


if __name__ == "__main__":
    main()
