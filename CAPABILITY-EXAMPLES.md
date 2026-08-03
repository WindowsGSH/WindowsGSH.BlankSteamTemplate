# WindowsGSH capability examples

These are focused shapes for module authors, not claims made by the blank template. Keep only capabilities the target server actually supports and that you can test.

## Readiness

Implement `IModuleReadinessCapability.CheckReadinessAsync` to return concrete checks such as executable/config existence, accepted EULA, required token presence (without returning the token), available runtime, and port validity. A missing optional feature is informational; a missing start executable is an error.

```csharp
public Task<IReadOnlyList<ReadinessCheckResult>> CheckReadinessAsync(
    ServerInstance instance, CancellationToken token)
{
    token.ThrowIfCancellationRequested();
    var executable = Path.Combine(instance.InstallPath, Runtime.StartPath);
    IReadOnlyList<ReadinessCheckResult> checks =
    [
        File.Exists(executable)
            ? ReadinessCheckResult.Pass("Executable", "Server executable found.")
            : ReadinessCheckResult.Fail("Executable", "Install or verify the server first.")
    ];
    return Task.FromResult(checks);
}
```

Use the constructors/helpers present in the current host source; readiness result APIs may evolve.

## Existing-server import

`IModuleExistingServerImportCapability` is required. `CanImport` verifies the actual executable. `PreviewImportAsync` returns an install path, supported non-secret settings, and redacted warnings. Accept the direct install and a WindowsGSM root containing `serverfiles`; reject everything else. Preview must not write to the source.

The compiled template demonstrates this capability. A real module must also locate external saves/profiles and either migrate them explicitly or warn without guessing.

## Update and verify

Implement `IModuleUpdateCapability.UpdateAsync` only for a real game-specific updater that preserves configuration. Steam-backed modules normally use the host Steam workflow. Implement `IModuleVerifyCapability` when the module can safely invoke a supported verification path and state whether online verification is permitted.

```csharp
public bool AllowsOnlineVerification => false;

public Task<ModuleVerifyResult> VerifyAsync(ServerInstance instance, CancellationToken token)
{
    // Run the documented verifier or return Unsupported. Do not invent success.
    return Task.FromResult(new ModuleVerifyResult(
        ModuleVerifyOutcome.Unsupported,
        "This server has no supported file verifier."));
}
```

## Conditional fields and ports

Fields can use `visibleWhen`, but current port declarations are static:

```json
{ "key": "rcon.enabled", "label": "Enable RCON", "type": "Boolean", "defaultValue": false },
{ "key": "rcon.port", "label": "RCON Port", "type": "Port", "defaultValue": 27016,
  "visibleWhen": { "key": "rcon.enabled", "isTruthy": true } }
```

If the manifest declares that port, mark it `openExternally: false` unless public exposure is essential. Document that a disabled feature may remain in the static diagnostics inventory; never auto-forward a private/admin port merely to work around conditional modelling.

## Query

Implement `IModuleQueryCapability.QueryAsync` only after capturing a real response from a current server. Use the protocol-specific host client where one exists, bound timeouts, cancellation, and actionable messages. Do not label process supervision as A2S/UT3/REST and do not turn a temporary query failure into proof that the tracked process exited.

## RCON and command APIs

Implement `IModuleRconCapability.ExecuteRconCommandAsync` only for a compatible protocol. Validate host/port, require a configured password, pass cancellation to the client, and never include the password in returned messages or exceptions.

```csharp
if (string.IsNullOrWhiteSpace(password))
    throw new InvalidOperationException("RCON password is not configured.");

return await client.ExecuteAsync(host, port, password, command, token);
```

## Graceful stop

Implement `IModuleGracefulStopCapability.StopGracefullyAsync` only when a verified save-and-exit mechanism exists. Use a bounded wait. Session-ending paths must not force-kill after the graceful timeout; normal Stop may use an explicitly documented forced fallback.

Typical mechanisms are a vendor shutdown API, a tested RCON `save`/`quit` sequence, or a redirected console command. `CloseMainWindow` is not proof of graceful save behavior.

## Backups

Manifest backup targets cover actual world/save/config state, not disposable binaries or assumed generic folders. Include external profile state only after resolving and validating its path. Test both backup and restore while the server is safely stopped.

## Redacted secrets

- Store credentials in `Password` fields.
- Never place secrets in `ModuleExistingServerImportProbe.Warnings`, readiness text, status/query messages, logs, exception messages, or support bundles.
- Do not echo full command lines when they contain passwords/tokens.
- Import warnings may name the setting that needs attention, never its value.
- Rotate any credential exposed during development.
