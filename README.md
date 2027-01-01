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

Use the [named agent workflow](docs/agent-workflow.md) to work with Bob, Spock, R2D2, Indy, James and Doc in GitHub Copilot or Codex.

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

### 0.6.0

- Merge pull request \#53 from yuyuki\:salon_fix (895ced8)
- Merge pull request \#52 from yuyuki\:salon (8c66700)
- Merge pull request \#51 from yuyuki\:fix_kitchen_2 (932a357)
- Merge pull request \#50 from yuyuki\:kitchen (311aff4)
- Merge pull request \#49 from yuyuki\/ManiacMansionReimagined\:automation\/changelog\-0\.5\.0 (73e22eb)

### 0.5.0

- Merge pull request \#48 from yuyuki\:jardin_inMansion (13f63bb)
- Merge pull request \#47 from yuyuki\:fix_key (f3c90df)
- Merge pull request \#46 from yuyuki\:2026\-12\-24\-interactions\-cloture\-jardin (335bf99)
- Merge pull request \#45 from yuyuki\:add_rooms (29d4959)
- Merge pull request \#44 from yuyuki\/ManiacMansionReimagined\:automation\/changelog\-0\.4\.0 (51238dd)

### 0.4.0

- Merge pull request \#43 from yuyuki\:update_load_menu (ce0bf33)
- Merge pull request \#42 from yuyuki\/fix_dialog2 (71e75a9)
- Merge pull request \#40 from yuyuki\/sonnette_ed (4c86440)
- Merge pull request \#39 from yuyuki\/update_spec_2 (09714a2)
- Merge pull request \#38 from yuyuki\:quitter_button (a299671)
- Merge pull request \#37 from yuyuki\:fix_dialog (31d27cc)
- Merge pull request \#36 from yuyuki\:save_load (6b6c430)
- Merge pull request \#35 from yuyuki\:feature\/ai\-npc\-dialogue (7458199)
- Merge pull request \#34 from yuyuki\/ManiacMansionReimagined\:build_android_ignore (d80fd48)
- Merge pull request \#33 from yuyuki\/ManiacMansionReimagined\:automation\/changelog\-0\.3\.0 (0ac9bf2)

### 0.3.0

- Merge pull request \#32 from yuyuki\:move_sln (753656d)
- Merge pull request \#31 from yuyuki\:scene01 (53c88c7)
- Merge pull request \#30 from yuyuki\:starting_game (c832dc1)
- Merge pull request \#29 from yuyuki\:feat\/animation\-depth\-all\-cast (b80023f)
- Merge pull request \#28 from yuyuki\:up_down_mouvement (3dfaf1b)
- Merge pull request \#27 from yuyuki\:sandy_syd_weird_ed_wendy (f471d57)
- Merge pull request \#26 from yuyuki\:fix_animation (7c8fad8)
- Merge pull request \#25 from yuyuki\:feat\/nurse\-edna\-animation (79d7c63)
- Merge pull request \#24 from yuyuki\:feat\/animations\-casting (6905819)
- Merge pull request \#23 from yuyuki\:feat\/animations\-01\-architecture (fa158ac)
- Merge pull request \#22 from yuyuki\:razor (6962977)
- Merge pull request \#21 from yuyuki\:docs\/agents\-poses\-animation (985691b)
- Merge pull request \#20 from yuyuki\:improve_walk_foot (f29a85c)
- Merge pull request \#19 from yuyuki\:features\/add_sprites (828e6bd)
- Merge pull request \#18 from yuyuki\:update_spec (6b1443a)
- Merge pull request \#17 from yuyuki\:features\/bernard_with_mcp (918d9bc)
- Merge pull request \#16 from yuyuki\:features\/mcp_godot_animation (6bb7373)
- Merge pull request \#14 from yuyuki\/ManiacMansionReimagined\:fix\/starting_workflow_under_condition (6722bfc)
- Merge pull request \#13 from yuyuki\:fix\/path_assets (44b2123)
- Merge pull request \#12 from yuyuki\:features\/animation_bernard (1757102)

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
