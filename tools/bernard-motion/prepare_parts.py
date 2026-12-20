"""Compatibility entry point for the original Bernard command."""
from pathlib import Path
from runpy import run_path

if __name__ == "__main__":
    run_path(str(Path(__file__).resolve().parents[1] / "sprite/prepare_parts.py"))["prepare"]("bernard")
