# Steam ID Converter

## Mandatory project skill
Use `steam-id-converter` for all work on this repository: implementation, review, bug fixes, refactoring, tests, UI, documentation, build and release preparation.
Select exactly one local copy, using native discovery when available:
- OpenAI Codex and compatible agents: `.agents/skills/steam-id-converter/SKILL.md`.
- Claude Code: `.claude/skills/steam-id-converter/SKILL.md`.
- Other agents: use their supported discovery mechanism or the `.agents/skills/` copy.
If the preferred copy is unavailable, use the identical alternative. Never load both copies simultaneously. Resolve references relative to the selected SKILL.md. Report missing instructions; do not claim compliance with unread files.

## Non-negotiable requirements
- Read the complete coding standards and the relevant project references. Explicit current user instructions and verified project contracts override general defaults.
- Preserve the .NET 8 Windows WinForms application and MSTest configuration. Do not impose .NET Framework 4.8 restrictions or migrate to another framework/test runner without authorization.
- Keep conversion, parsing, presentation, preset parsing and settings storage distinct. SteamUtil accepts account zero; the input parser rejects zero consistently. Preserve the inclusive maximum account number and exact unsigned arithmetic.
- Preserve the settings file schema, preset order and theme behavior. Isolate tests from actual user.config and global settings state. Do not silently relocate or overwrite user settings.
- Preserve native control behavior and deterministic UI-thread resource ownership. Validate ABI against the Windows SDK, not merely existing declarations. Never treat successful managed tests as proof of native painting correctness.
- Keep scope narrow and preserve unrelated uncommitted changes. Honor static-only requests; report actual build/test/visual verification and limitations.
- Never commit, push, publish or release without explicit authorization. Keep technical skill copies byte-identical. Private NOTES.md is local only: do not use it as technical instruction, stage it, copy it into shared documentation or include it in public deliveries. Do not edit .gitignore for it.
