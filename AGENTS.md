# AGENTS.md — Changan-App-Installer (release repository)

This repository is **closed-source**: it holds the end-user README, preview media and the
binary release assets only. The application's source lives elsewhere and must never be
committed or pushed here.

## Never commit or push

- C# sources or build inputs: `*.cs`, `*.csproj`, `*.sln`, `obj/`, `*.pdb`, `src/`
- Test data and local state: `apk/`, `app_settings.json`, `app_labels.txt`, `startup_error.log`
- Anything else that is not a release binary, a release asset or documentation

Release downloads are attached to GitHub Releases as a single ZIP, never committed.
The ZIP contains the exe, `tools\` (adb only), `fonts\`, `cert.jks` and `README.txt`; it must
contain zero source files.

## Commit authorship (strict)

Every commit must be authored and committed by the repository owner:

```
user.name  = mintess-jpg
user.email = suleymanoff735@gmail.com
```

These are set in this clone's local git config. Do not override them with
`git -c user.name=...`, `--author` or a different global identity.

## No AI attribution

Commit messages must not contain:

- `Co-Authored-By: Codebuff ...` / `Co-Authored-By: Freebuff ...`
- `Generated with Codebuff` / `Generated with Freebuff` (with or without the robot emoji)
- any other trailer crediting an AI tool

A local `prepare-commit-msg` hook strips those lines before the message is recorded, and
history has been rewritten to remove earlier ones. Keep new messages clean: one or two
specific sentences, no tool credit, no promotional footer.

## Brand and wording

- The product name is **Changan App Installer**. Never translate it: not in UI strings, window
  titles, diagnostics, README, release notes or asset file names.
- Say **Changan head units** (or "Changan headunit" when singular). Never write "Qiyuan" and
  never name an Android version.

## Releases

- Tag format `vX.Y.Z`; test builds are published with `--prerelease`.
- Release notes are written in Azerbaijani, English and Russian, matching the v1.0.0 layout
  (asset table, what's new, install steps, requirements, SHA-256 checksum).
- Attach exactly one asset per release, named `Changan-App-Installer-vX.Y.Z.zip`.
