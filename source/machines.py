"""Rebuild the nine original expedition sheets from their hand-authored pixel cels."""
from pathlib import Path
from subprocess import run

if __name__ == "__main__":
    root = Path(__file__).resolve().parents[1]
    run(["node", "source/atlas/Foundry.js", "pitch", "flare", "brine", "arcjet",
         "rime", "shepherd", "atlasBot", "choir", "mother"], cwd=root, check=True)
