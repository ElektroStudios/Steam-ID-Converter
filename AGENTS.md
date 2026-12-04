# Steam ID Converter

## Mandatory project skill
Use `steam-id-converter` for all work on this repository: implementation, review, bug fixes, refactoring, tests, UI, documentation, build and release preparation.
Select exactly one local copy, using native discovery when available:
- OpenAI Codex and compatible agents: `.agents/skills/steam-id-converter/SKILL.md`.
- Claude Code: `.claude/skills/steam-id-converter/SKILL.md`.
- Other agents: use their supported discovery mechanism or the `.agents/skills/` copy.
If the preferred copy is unavailable, use the identical alternative. Never load both copies simultaneously. Resolve references relative to the selected SKILL.md. Report missing instructions; do not claim compliance with unread files.

## Active edition
- Work exclusively under `Source/WPF (new)/` for application and test changes. Open `Source/WPF (new)/Steam ID Converter.sln`. Both projects target `net8.0-windows` with strict VB.NET options. Use WPF and MSTest.
- `Source/Windows Forms (legacy)/` is frozen for historical reference. Leave every file there untouched. Exclude it from restore, build, tests, analysis, formatting, packaging and release updates. Both editions have identical solution and project names. Always qualify paths.
- Keep the offline conversion API, input policy, ordered presets and settings format separate from presentation. Preserve the inclusive maximum account number and the different zero policies of the converter and parser.
- Verify WPF interaction on Windows. Distinguish static checks, compilation, test execution and visual inspection. Isolate all test settings and respect static-only requests.

## Delivery
- Follow explicit user instructions, protect unrelated edits and report verification limits. Never commit, push, tag or publish without authorization.
- Keep the two technical skill trees byte-identical. The Claude-only `NOTES.md` is private and local. Exclude it from instructions, staging, public documentation and deliveries. Do not change .gitignore for it.
