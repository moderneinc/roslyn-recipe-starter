using MyAnalyzer.Tests.Verifiers;
using Verifier = MyAnalyzer.Tests.Verifiers.CSharpCodeFixVerifier<MyRoslynRecipe.Analyzers.SpeedOfLightAnalyzer, MyAnalyzer.SpeedOfLightCodeFixProvider>;

namespace MyAnalyzer.Tests;

public class SpeedOfLightCodeFixProviderTests
{
    [Test]
    public async Task SetSpeedHigherThenSpeedOfLight_ReplaceWithSpeedOfLight()
    {
        const string before = """
            namespace Sample;
            public class Program
            {
                public void Main()
                {
                    var spaceship = new Spaceship();
                    spaceship.SetSpeed({|MY0001:300000000|});
                }
            }

            public class Spaceship
            {
                public void SetSpeed(long speed) {}
            }

            """;

        const string after = """
            namespace Sample;
            public class Program
            {
                public void Main()
                {
                    var spaceship = new Spaceship();
                    spaceship.SetSpeed(299792458);
                }
            }

            public class Spaceship
            {
                public void SetSpeed(long speed) {}
            }

            """;

        await Verifier.VerifyCodeFixAsync(before, after, Assemblies.Net100);
    }
}