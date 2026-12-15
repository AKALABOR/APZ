namespace ArchPZ.Demo.Architecture;

public enum ArchitecturalStyle
{
    Monolith,
    ModularMonolith,
    Microservices
}

public sealed record ContextContract(string SourceContext, string TargetContext, string ContractName);
