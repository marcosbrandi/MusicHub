using Xunit;
namespace MusicHub.Application.Tests;
public sealed class AssemblySmokeTests { [Fact] public void Assembly_is_loadable() => Assert.NotNull(typeof(MusicHub.Application.AssemblyMarker).Assembly); }
