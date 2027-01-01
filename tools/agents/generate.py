"""Generate Codex and Copilot agents from .agents/roles (Python 3.11+)."""

import argparse
import json
from pathlib import Path
import tomllib


ROOT = Path(__file__).resolve().parents[2]
ROLES = ROOT / ".agents/roles"


def quote(value):
    return json.dumps(value, ensure_ascii=False)


def render(source):
    name = source.stem
    data = tomllib.loads(source.read_text(encoding="utf-8"))
    instructions = "Appliquer AGENTS.md.\n\n" + data["instructions"].strip()
    description = quote(data["description"])
    codex = [
        f"name = {quote(name)}",
        f"description = {description}",
    ]
    if "effort" in data:
        codex.append(f'model_reasoning_effort = {quote(data["effort"])}')
    # Escape the text as a TOML basic string, keeping line breaks readable.
    body = "\n".join(quote(line)[1:-1] for line in instructions.splitlines())
    codex.extend(['developer_instructions = """', body, '"""', "", "[features]"])
    codex.extend(f"{k} = {quote(v)}" for k, v in data["features"].items())
    toml = "\n".join(codex) + "\n"
    if tomllib.loads(toml)["developer_instructions"].strip() != instructions:
        raise ValueError(f"Instructions altérées pour {name}")

    copilot = ["---", f"name: {name}", f"description: {description}", "target: github-copilot"]
    if "models" in data:
        copilot.extend([f'model: {quote(data["models"])}', "model-policy: required"])
    copilot.extend([f'tools: {quote(data["tools"])}', "user-invocable: true", "---", "", instructions])
    return {
        ROOT / f".codex/agents/{name}.toml": toml,
        ROOT / f".github/agents/{name}.agent.md": "\n".join(copilot) + "\n",
    }


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--check", action="store_true", help="Vérifier sans écrire")
    args = parser.parse_args()
    outputs = {}
    for source in sorted(ROLES.glob("*.toml")):
        outputs.update(render(source))
    if not outputs:
        parser.error("Aucun rôle trouvé")

    stale = False
    for path, content in outputs.items():
        if path.is_file() and path.read_text(encoding="utf-8") == content:
            continue
        stale = True
        print(path.relative_to(ROOT))
        if not args.check:
            path.parent.mkdir(parents=True, exist_ok=True)
            path.write_text(content, encoding="utf-8", newline="\n")
    for folder, pattern in [(".codex/agents", "*.toml"), (".github/agents", "*.agent.md")]:
        for path in (ROOT / folder).glob(pattern):
            if path not in outputs:
                parser.error(f"Fiche sans source à examiner : {path.relative_to(ROOT)}")
    if args.check and stale:
        raise SystemExit(1)


if __name__ == "__main__":
    main()
