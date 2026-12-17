using Xunit;
namespace MusicHub.Api.Tests;
public sealed class ApiSmokeTests { [Fact] public void Api_assembly_is_loadable() => Assert.NotNull(typeof(Program).Assembly); }
