using System.Threading.Tasks;
using MyAnalyzer.Tests.Verifiers;
using Verifier = MyAnalyzer.Tests.Verifiers.CSharpAnalyzerVerifier<MyRoslynRecipe.Analyzers.SpeedOfLightAnalyzer>;

namespace MyAnalyzer.Tests;

public class SpeedOfLightAnalyzerTests
{
    [Test]
    public async Task SetSpeedHigherThenSpeedOfLight_AlertDiagnostic()
    {
        const string text = """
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

        await Verifier.VerifyAnalyzerAsync(text, Assemblies.AspNet100);
    }
}