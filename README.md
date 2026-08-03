# WindowsGSH Blank Steam Template

[![WindowsGSH](.github/assets/windowsgsh-badge.svg)](https://windowsgsh.com)
[![Status](https://img.shields.io/badge/status-authoring_template-64748B)](#purpose)
[![Template version](https://img.shields.io/badge/dynamic/json?url=https%3A%2F%2Fraw.githubusercontent.com%2FWindowsGSH%2FWindowsGSH.BlankSteamTemplate%2Fmain%2FBlankSteamTemplate.mod%2Fmodule.json&query=%24.version&prefix=v&label=template&color=0F766E)](BlankSteamTemplate.mod/module.json)
[![Requires WindowsGSH](https://img.shields.io/badge/dynamic/json?url=https%3A%2F%2Fraw.githubusercontent.com%2FWindowsGSH%2FWindowsGSH.BlankSteamTemplate%2Fmain%2FBlankSteamTemplate.mod%2Fmodule.json%3Fbadge%3Dminimum&query=%24.minimumWindowsGshVersion&prefix=v&label=requires%20WindowsGSH&color=2563EB)](BlankSteamTemplate.mod/module.json)
[![Licence](https://img.shields.io/badge/licence-MIT-64748B)](LICENSE.md)

## Purpose

This repository is non-installable authoring scaffolding for a native WindowsGSH Steam dedicated-server module. It is not a game module: Steam app `000000`, `server.exe`, ports, paths, and settings are deliberately placeholders. Copy it into a new repository and replace every game-specific assumption before importing or publishing it.

## Compatibility

The template targets module API `1.0` and WindowsGSH `0.1.0` or newer. Its C# source uses the current `ManifestBackedGameServerModule` and live `IModuleExistingServerImportCapability` contracts. Re-run the conformance harness whenever the host API changes.

## Getting started

1. Copy this repository and rename `BlankSteamTemplate.mod` for the game.
2. Replace manifest identity, repository links, Steam app ID/login behavior, executable/process names, arguments, fields, ports, backups, and addons.
3. Rename the C# file, namespace, class, and manifest `entry` together.
4. Replace the example config writer/reader and import probe with the game’s real files and paths.
5. Remove every unused example field and endpoint. Never claim query, RCON, readiness, graceful stop, or update merely because an interface exists.
6. Write the game-module README and security guidance from verified behavior, then run the validation harness and live checklist.

## Structure

```text
WindowsGSH.MyGame/
  README.md
  SECURITY.md
  LICENSE.md
  MyGame.mod/
    module.json
    MyGameModule.cs
    author.png
  tests/
    MyGame.Conformance/
```

WindowsGSH can import a `.mod` folder or a repository/ZIP containing one. Module import copies the payload and excludes development output such as `.git`, `bin`, and `obj`.

## Extension points

- `module.json` owns identity, compatibility, Steam install metadata, executable/process discovery, UI fields, port surface, backups, and addon declarations.
- `steam.customArguments` is only for exceptional module-authored SteamCMD option tokens. WindowsGSH parses it with Windows command-line quoting and rejects additional `+commands`; use dedicated Steam manifest fields wherever possible.
- `ManifestBackedGameServerModule` supplies safe manifest-backed defaults. Override only real game-specific behavior.
- `WriteConfigFileSettingsAsync` and `ReadConfigFileSettingsAsync` must preserve unrelated vendor/user settings and atomically manage the game’s real config.
- `IModuleExistingServerImportCapability` must verify a direct install and WindowsGSM `serverfiles`, preview supported settings without modifying source, and warn about external save/profile state.
- Query, RCON, update, readiness, console-command, graceful-stop, and verify interfaces must be implemented and tested before advertising those capabilities.
- Port definitions use exactly one of `configField`, `fixedValue`, or `offsetFrom`; private/admin ports set `openExternally: false`. The current static port model cannot conditionally remove a port when a feature is disabled.

Current API-shaped examples are in [CAPABILITY-EXAMPLES.md](CAPABILITY-EXAMPLES.md). They intentionally stay separate from the minimal compiled template.

## Validation checklist

- [ ] Replace every placeholder ID, URL, app ID, executable, process, config path, port, backup, and addon.
- [ ] Load through the current C# loader with no validation errors or unexpected warnings.
- [ ] Prove fresh install/update and executable layout using the declared Steam login mode.
- [ ] Verify all visible fields affect config or launch; remove decorative secrets and ports.
- [ ] Test direct and WindowsGSM import Preview, Copy, Adopt, source preservation, and imported lifecycle.
- [ ] Capture query/admin protocols and listening sockets; keep unproven status process-only.
- [ ] Test graceful Stop, forced fallback, reattachment, backup/restore, Server Doctor, manual forwarding, and opt-in UPnP.
- [ ] Confirm diagnostics and warnings never expose passwords, tokens, keys, or private paths unnecessarily.

Run the local loader harness from `D:\GIT\Modules` (or provide another app checkout path):

```powershell
dotnet run --configuration Release --project WindowsGSH.BlankSteamTemplate\tests\BlankSteamTemplate.Conformance\BlankSteamTemplate.Conformance.csproj -p:WindowsGshRoot=D:\GIT\WindowsGSH
```

## Known limitations

- The checked-in manifest is intentionally not a runnable game definition.
- Capability examples require adaptation and protocol-specific tests; they are not copy/paste certification.
- The example config writer is simple scaffolding, not a preservation strategy suitable for publication.
- Live tests require the target game and cannot be replaced by the loader harness.

## Support

Report template defects at <https://github.com/WindowsGSH/WindowsGSH.BlankSteamTemplate>. Game-specific support belongs in the finished module repository.

## Support development

If you like the work I do and would like to support continued WindowsGSH and module development, you can contribute here:

- [Ko-fi](https://ko-fi.com/shenniko)
- [PayPal](https://paypal.me/shenniko)

## Trust and source

C# modules execute with WindowsGSH's permissions. Review all code and dependencies, keep source readable, obtain binaries from legitimate sources, and follow [SECURITY.md](SECURITY.md). WindowsGSH cannot guarantee third-party modules.
