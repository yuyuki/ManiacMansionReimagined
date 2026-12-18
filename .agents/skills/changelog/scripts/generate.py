"""Rebuild the release section from stable tags on main's first-parent chain."""
import argparse
from pathlib import Path
import re
import subprocess

VERSION = re.compile(r"(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)")
START = "<!-- changelog:start -->"
END = "<!-- changelog:end -->"


def git(*args):
    return subprocess.check_output(["git", *args], encoding="utf-8").rstrip("\n")


def releases(tag, main):
    if main not in ("main", "origin/main") or not VERSION.fullmatch(tag):
        raise SystemExit("Expected X.Y.Z and main or origin/main")
    if git("rev-parse", "--is-shallow-repository") != "false":
        raise SystemExit("Full history required")
    ref = "refs/heads/main" if main == "main" else "refs/remotes/origin/main"
    chain = git("rev-list", "--first-parent", "--reverse", ref).splitlines()
    positions = {sha: i for i, sha in enumerate(chain)}
    found = []
    for name in git("tag", "--list", "[0-9]*.[0-9]*.[0-9]*").splitlines():
        match = VERSION.fullmatch(name)
        if match:
            sha = git("rev-parse", f"refs/tags/{name}^{{}}")
            if sha in positions:
                found.append((positions[sha], tuple(map(int, match.groups())), name, sha))
    if tag not in {row[2] for row in found}:
        raise SystemExit("Missing tag or target outside main's first-parent history")
    return sorted(found)


def render(rows):
    sections = []
    previous = None
    for _, version, name, sha in rows:
        interval = f"{previous}..{sha}" if previous else sha
        entries = []
        for line in git("log", "--first-parent", "--format=%h %s", interval).splitlines():
            short, _, subject = line.partition(" ")
            if subject.startswith("docs(changelog):") or (
                subject.startswith("Merge pull request #") and "/automation/changelog-" in subject
            ):
                continue
            safe = re.sub(r"([^\w\s])", r"\\\1", subject)
            entries.append(f"- {safe} ({short})")
        sections.append((version, f"### {name}\n\n" + ("\n".join(entries) or "- No other changes.")))
        previous = sha
    return "\n\n".join([START, "## Changelog", *(s for _, s in sorted(sections, reverse=True)), END])


def update(tag, main):
    block = render(releases(tag, main))
    path = Path("README.md")
    original = path.read_bytes().decode("utf-8")
    newline = "\r\n" if "\r\n" in original else "\n"
    block = block.replace("\n", newline)
    if START not in original and END not in original:
        result = original.rstrip("\r\n") + newline * 2 + block + newline
    elif original.count(START) == original.count(END) == 1 and original.index(START) < original.index(END):
        result = original.split(START)[0] + block + original.split(END)[1]
    else:
        raise SystemExit("Invalid README changelog markers")
    if result != original:
        path.write_bytes(result.encode("utf-8"))


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("tag")
    parser.add_argument("main", choices=["main", "origin/main"])
    args = parser.parse_args()
    update(args.tag, args.main)
