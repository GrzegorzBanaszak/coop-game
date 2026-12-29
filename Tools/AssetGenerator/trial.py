"""Run a bounded series sequentially, with one CLI invocation per job."""
import argparse
import json
from pathlib import Path
import subprocess
import sys

CLI = Path(__file__).with_name("ai.py")
CASES = (
    ("scene", "--scene", "guild_reception"),
    ("scene", "--scene", "tavern", "--emotion", "happy"),
    ("scene", "--scene", "forest"),
    ("expression", "--emotion", "happy"),
    ("expression", "--emotion", "angry"),
    ("expression", "--emotion", "sad"),
)


def command(character, case):
    return [sys.executable, "-B", str(CLI), *case, "--character", character, "--json"]


def measure():
    try:
        return int(subprocess.check_output(
            ["nvidia-smi", "--id=0", "--query-gpu=memory.used", "--format=csv,noheader,nounits"],
            timeout=3, text=True).strip())
    except (OSError, ValueError, subprocess.SubprocessError):
        return None


def trial(args):
    cases = CASES[args.start-1:args.start-1+args.limit]
    if not cases:
        raise ValueError("Empty trial")
    for case in cases:
        subprocess.run(command(args.character, case) + ["--dry-run"], check=True, stdout=subprocess.DEVNULL)
    if args.dry_run:
        return {"validated": len(cases)}
    runs = []
    peaks = []
    for case in cases:
        peak = 0
        with subprocess.Popen(command(args.character, case), stdout=subprocess.PIPE, text=True) as process:
            while True:
                peak = max(peak, measure() or 0)
                try:
                    output, _ = process.communicate(timeout=3)
                    break
                except subprocess.TimeoutExpired:
                    continue
            if process.returncode:
                raise RuntimeError(f"Stopped at {case}, check queue and job.json before resuming")
            result = json.loads(output)
        runs.append(result["run"])
        peaks.append(peak or None)
        print(case, runs[-1], result["generationTime"], peak, "MiB", file=sys.stderr, flush=True)
    sheet = subprocess.check_output(command(args.character, ["compare", "--runs", *runs]), text=True)
    return dict(json.loads(sheet), gpu0PeakSamplesMiB=peaks)


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("--character", required=True)
    parser.add_argument("--start", type=int, choices=range(1, 7), default=1)
    parser.add_argument("--limit", type=int, choices=range(1, 7), required=True)
    parser.add_argument("--dry-run", action="store_true")
    print(json.dumps(trial(parser.parse_args())))
