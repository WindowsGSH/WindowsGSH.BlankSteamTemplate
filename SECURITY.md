# Security policy

## Security and trust

The Blank Steam Template authoring scaffolding; completed C# modules execute with the current user's Windows permissions. WindowsGSH cannot guarantee arbitrary third-party or modified modules. Review source, manifests, dependencies, and download origins before use.

## Download modules safely

Copy the template only from the official repository or another source you trust. Replace every placeholder and review all source, dependencies, downloads, hashes, archive paths, and executable destinations before publishing a derived module.

## Protect credentials and server data

Never place passwords, tokens, keys, or credentials in names, warnings, logs, exception text, import warnings, or support bundles. Use protected password fields, redact diagnostics, and document rotation after exposure.

## Report a vulnerability

Use the [private repository advisory page](https://github.com/WindowsGSH/WindowsGSH.BlankSteamTemplate/security/advisories/new). Do not publish exploits, credentials, private server data, or unredacted diagnostics.

## Include in a report

Include template and host API versions, the derived module context, reproduction steps, impact, and sanitized diagnostics.

## Supported versions

Security fixes target the latest template version and current WindowsGSH module API unless stated otherwise.

