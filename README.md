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

Before writing a scene specification, check the [interaction register](docs/interactions.md) for shared objects, passages and timed events. Link the relevant IDs from the spec and record results for both prepared scenarios and actual playthroughs in the register.

Use the [named agent workflow](docs/agent-workflow.md) to work with Bob, Spock, R2D2, James and Doc in GitHub Copilot or Codex.

# LLM
Usage of Qwen3.5-2B-Q4_K_M.gguf (https://huggingface.co/lmstudio-community/Qwen3.5-2B-GGUF/blob/main/Qwen3.5-2B-Q4_K_M.gguf)

```
aria2c.exe `
  "https://huggingface.co/lmstudio-community/Qwen3.5-2B-GGUF/resolve/main/Qwen3.5-2B-Q4_K_M.gguf" `
  --out=Qwen3.5-2B-Q4_K_M.gguf `
  --continue=true
```

<!-- changelog:start -->

## Changelog

### 0.2.0

- Merge pull request \#10 from yuyuki\:features\/refonte (ce1918e)

### 0.1.0

- Merge pull request \#8 from yuyuki\:fix\/optimize_agents (97e60a7)
- Merge pull request \#7 from yuyuki\:features\/add_agents (ece5cd1)
- Merge pull request \#6 from yuyuki\:feat\/add\-godot (b0ccaf2)
- feat\/add\-godot (8c171b7)
- addj_godot (bdaf93a)
- feat\/1\-create\-first\-scene (ca01e78)
- Add Bernard\'s walk cycle sprite and animation frames (7c4ee18)
- add images (8ba09d3)
- Update project configuration and add localization files for English and French (fcaa93f)
- Add initial structure and resources for \"Maniac Mansion Reimagined\" (1bbb189)
- Add project instructions and guidelines for AI integration (7c95ef3)
- Add Maniac Mansion Resources (2e568ba)
- Initial commit (5976a58)

<!-- changelog:end -->
