using WindowsGSH.Core.Modules;

try
{
    var repository = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));
    var module = new CSharpModuleLoader().Load(Path.Combine(repository, "BlankSteamTemplate.mod"));
    Require(module.Id == "blank-steam-template", "module id");
    Require(module.Version == "0.2.0", "template version");
    Require(module is IModuleExistingServerImportCapability, "live import example");
    Require(module.GetConfigFields().Any(field => field.Key == "network.port"), "config fields");
    Require(module.GetPorts().Any(port => port.Id == "game" && port.Required), "required game port");
    Require(module.GetPorts().Single(port => port.Id == "rcon").OpenExternally == false, "private RCON example");
    Console.WriteLine("Blank Steam Template loader conformance passed.");
    return 0;
}
catch (Exception exception)
{
    Console.Error.WriteLine("CONFORMANCE FAILED: " + exception);
    return 1;
}

static void Require(bool condition, string name)
{
    if (!condition) throw new InvalidOperationException("Assertion failed: " + name);
}
