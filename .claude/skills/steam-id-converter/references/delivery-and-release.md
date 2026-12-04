# Delivery and release

## Release metadata

- Read Version from the WPF application project. For 2.0 the manifest identity is 2.0.0.0 and the title displays 2.0 dynamically. Check both on a requested version change. Keep the archived edition frozen.
- Keep Docs/CHANGELOG.md concise. For 2.0 retain the WPF rebuild and DPI/rendering bullets only. Keep implementation details, intermediate fixes and CI housekeeping in engineering documentation. Label historical screenshots accurately.
- Verify installer metadata and embedded application files independently before distributing a setup executable. The repository's Inno Setup archive is separate from the CI ZIP.

## CI

- Both Windows jobs restore and build the solution under `Source/WPF (new)/` in Release. Run its MSTest project and check the TRX for actual execution. See [verification](testing-and-verification.md).
- AppVeyor publishes only the WPF application project after successful tests. Archive the contents of the publish directory. Check the executable, runtime files and configuration. Exclude test hosts, test assemblies, user.config and legacy output.
- GitHub Actions runs commands from the WPF root. Keep SonarScanner begin, build, tests and end in the same directory. Restrict sonar.projectBaseDir to this tree. Without SONAR_TOKEN, build and tests still run. Confirm hosted results separately.

## Handoff

- Package requested changes at repository-relative paths and list removals explicitly. For a complete source handoff preserve the requested directory structure and keep the two editions separate. Exclude generated output, machine settings, private notes and credentials.
- Keep technical files in both skill trees byte-identical. Never include Claude's local NOTES.md. Report actual validation and limitations. Supply an English commit title and body when requested. Never commit, push, tag or release without authorization.
