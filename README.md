# ManiacMansionReimagined
**Maniac Mansion AI Enhanced** — A modern reinterpretation powered by AI. Built with Godot, featuring enhanced graphics and sound, dynamic animations, and natural language conversations with NPCs instead of fixed dialogue choices. A classic reborn as a living, immersive experience.

## Project guide

```mermaid
flowchart LR
    A[Player input] --> B[Godot .NET game]
    B --> C[Game rules]
    C --> D[Scene and animation]
    E[Separate dialogue prototype] --> F[Local language model]
```

See the [game setup](game/README.md), [architecture and agent workflows](docs/architecture.md), [dialogue design](docs/ai_dialogue_design.md) and [release guide](docs/releases.md).

Use the [named agent workflow](docs/agent-workflow.md) to work with Bob, Spock, R2D2, James and Doc in GitHub Copilot or Codex.

# LLM
Usage of Qwen3.5-2B-Q4_K_M.gguf (https://huggingface.co/lmstudio-community/Qwen3.5-2B-GGUF/blob/main/Qwen3.5-2B-Q4_K_M.gguf)

```
aria2c.exe `
  "https://huggingface.co/lmstudio-community/Qwen3.5-2B-GGUF/resolve/main/Qwen3.5-2B-Q4_K_M.gguf" `
  --out=Qwen3.5-2B-Q4_K_M.gguf `
  --continue=true
```
