using System.Reflection;

namespace Cortex.UnitTests;

/// <summary>
/// Testes de arquitetura (T1.1) que garantem, por reflection, as regras de dependência
/// definidas em docs/02-ARCHITECTURE.md:
/// <list type="bullet">
///   <item><description><c>Cortex.Domain</c> não depende de nenhuma outra camada nem de pacotes externos.</description></item>
///   <item><description><c>Cortex.Application</c> só pode depender de <c>Cortex.Domain</c>.</description></item>
///   <item><description><c>Cortex.Infrastructure</c> e <c>Cortex.McpServer</c> nunca são referenciadas pelas camadas internas.</description></item>
/// </list>
/// </summary>
public sealed class CleanArchitectureTests
{
    private const string DomainAssembly = "Cortex.Domain";
    private const string ApplicationAssembly = "Cortex.Application";
    private const string InfrastructureAssembly = "Cortex.Infrastructure";
    private const string McpServerAssembly = "Cortex.McpServer";

    [Theory]
    [InlineData(DomainAssembly)]
    [InlineData(ApplicationAssembly)]
    [InlineData(InfrastructureAssembly)]
    [InlineData(McpServerAssembly)]
    public void LayerAssembly_ShouldBeAvailableToTheTestProject(string assemblyName)
    {
        // Garante que a assembly da camada existe no output e pode ser inspecionada.
        Assert.NotNull(LoadLayer(assemblyName));
    }

    [Fact]
    public void Domain_ShouldNotReferenceAnyOtherCortexLayer()
    {
        var references = ReferencedAssemblyNames(LoadLayer(DomainAssembly));

        Assert.DoesNotContain(ApplicationAssembly, references);
        Assert.DoesNotContain(InfrastructureAssembly, references);
        Assert.DoesNotContain(McpServerAssembly, references);
    }

    [Fact]
    public void Domain_ShouldNotReferenceExternalPackages()
    {
        var references = ReferencedAssemblyNames(LoadLayer(DomainAssembly));

        // Domain é o núcleo puro: apenas assemblies da BCL (System.*, netstandard ou mscorlib).
        var externalReferences = references
            .Where(name => !IsFrameworkAssembly(name))
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();

        Assert.Empty(externalReferences);
    }

    [Fact]
    public void Application_ShouldOnlyDependOnDomainAmongCortexLayers()
    {
        var references = ReferencedAssemblyNames(LoadLayer(ApplicationAssembly));

        Assert.DoesNotContain(InfrastructureAssembly, references);
        Assert.DoesNotContain(McpServerAssembly, references);

        var cortexReferences = references
            .Where(name => name.StartsWith("Cortex.", StringComparison.Ordinal))
            .ToArray();

        Assert.All(cortexReferences, reference => Assert.Equal(DomainAssembly, reference));
    }

    private static Assembly LoadLayer(string assemblyName)
    {
        var assemblyPath = Path.Combine(AppContext.BaseDirectory, $"{assemblyName}.dll");

        Assert.True(
            File.Exists(assemblyPath),
            $"A assembly '{assemblyName}' não foi encontrada em '{AppContext.BaseDirectory}'.");

        return Assembly.LoadFrom(assemblyPath);
    }

    private static HashSet<string> ReferencedAssemblyNames(Assembly assembly) =>
        assembly
            .GetReferencedAssemblies()
            .Select(reference => reference.Name!)
            .ToHashSet(StringComparer.Ordinal);

    private static bool IsFrameworkAssembly(string name) =>
        name is "netstandard" or "mscorlib"
        || name.StartsWith("System", StringComparison.Ordinal);
}
