using Xunit;
namespace MusicHub.Domain.Tests;
public sealed class AssemblySmokeTests { [Fact] public void Assembly_is_loadable() => Assert.NotNull(typeof(MusicHub.Domain.AssemblyMarker).Assembly); }
