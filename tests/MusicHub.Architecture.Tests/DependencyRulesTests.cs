using Xunit;
namespace MusicHub.Architecture.Tests;
public sealed class DependencyRulesTests {
[Fact] public void Domain_does_not_reference_application_or_infrastructure() { var refs = typeof(MusicHub.Domain.AssemblyMarker).Assembly.GetReferencedAssemblies(); Assert.DoesNotContain(refs, r => r.Name is "MusicHub.Application" or "MusicHub.Infrastructure"); }
[Fact] public void Application_does_not_reference_infrastructure() { var refs = typeof(MusicHub.Application.AssemblyMarker).Assembly.GetReferencedAssemblies(); Assert.DoesNotContain(refs, r => r.Name == "MusicHub.Infrastructure"); }
}
