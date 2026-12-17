using Xunit;
namespace MusicHub.Infrastructure.Tests;
public sealed class AssemblySmokeTests { [Fact] public void Assembly_is_loadable() => Assert.NotNull(typeof(MusicHub.Infrastructure.AssemblyMarker).Assembly); }
