"""
tts/infer.py - KannadaAI TTS Inference
=======================================
Synthesizes Kannada text to speech.
Called as a subprocess from C# TtsBridgeService.

Usage:
    python tts/infer.py --text "ನಮಸ್ಕಾರ" --dialect mysuru --output output.wav

Output (JSON to stdout):
    {"audio_path": "output.wav", "dialect": "mysuru", "duration": 1.4}

Requirements:
    pip install TTS  (Coqui TTS)
    -- OR --
    Use Vakyansh TTS (AI4Bharat) for better Kannada quality
"""

import argparse
import json
import sys
import os
import time


def synthesize_coqui(text: str, output_path: str, dialect_id: str) -> float:
    """Synthesize using Coqui TTS (open source, runs locally)."""
    from TTS.api import TTS
    import torchaudio

    # Use a multilingual model that supports Kannada
    # Replace with a fine-tuned Kannada model when available
    tts = TTS(model_name="tts_models/multilingual/multi-dataset/xtts_v2", gpu=True)

    # Map dialect to speaker style (expand as we record dialect voices)
    speaker_map = {
        "mysuru":            None,   # Default voice
        "north_karnataka":   None,
        "coastal_karnataka": None,
    }

    tts.tts_to_file(
        text=text,
        language="kn",
        speaker=speaker_map.get(dialect_id),
        file_path=output_path,
    )

    # Get duration
    waveform, sr = torchaudio.load(output_path)
    return waveform.shape[1] / sr


def synthesize_vakyansh(text: str, output_path: str) -> float:
    """
    Placeholder for Vakyansh TTS (AI4Bharat).
    Vakyansh has better Kannada voice quality.
    Install: https://github.com/Open-Speech-EkStep/vakyansh-tts
    """
    raise NotImplementedError(
        "Vakyansh TTS integration coming soon. "
        "See: https://github.com/Open-Speech-EkStep/vakyansh-tts"
    )


def main():
    parser = argparse.ArgumentParser(description="KannadaAI TTS inference")
    parser.add_argument("--text",    required=True,          help="Kannada text to synthesize")
    parser.add_argument("--dialect", default="mysuru",       help="Target dialect voice")
    parser.add_argument("--output",  default="output.wav",   help="Output WAV file path")
    parser.add_argument("--engine",  default="coqui",        help="TTS engine: coqui or vakyansh")
    args = parser.parse_args()

    try:
        if args.engine == "coqui":
            duration = synthesize_coqui(args.text, args.output, args.dialect)
        elif args.engine == "vakyansh":
            duration = synthesize_vakyansh(args.text, args.output)
        else:
            raise ValueError(f"Unknown TTS engine: {args.engine}")

        result = {
            "audio_path": os.path.abspath(args.output),
            "dialect":    args.dialect,
            "duration":   round(duration, 2),
        }
        print(json.dumps(result, ensure_ascii=False))

    except Exception as e:
        error = {"error": str(e), "audio_path": "", "dialect": args.dialect, "duration": 0.0}
        print(json.dumps(error, ensure_ascii=False), file=sys.stderr)
        sys.exit(1)


if __name__ == "__main__":
    main()
