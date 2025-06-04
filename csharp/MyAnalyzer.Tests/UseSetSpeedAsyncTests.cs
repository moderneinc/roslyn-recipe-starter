using System.Threading.Tasks;
using Xunit;
using VerifyCS = Microsoft.CodeAnalysis.CSharp.Testing.XUnit.CodeFixVerifier<
    MyAnalyzer.UseSetSpeedAsyncAnalyzer,
    MyAnalyzer.UseSetSpeedAsyncCodeFixProvider>;

namespace MyAnalyzer.Tests;

public class UseSetSpeedAsyncTests
{
    private const string SpaceshipClass = $$"""
                                            namespace MyAnalyzer.Sample
                                            {
                                                public class Spaceship
                                                {
                                                    public void SetSpeed(long speed) {}
                                                    public System.Threading.Tasks.Task SetSpeedAsync(long speed) => System.Threading.Tasks.Task.CompletedTask;
                                                }
                                            }
                                            """;

    [Fact]
    public async Task NoDiagnosticInNonAsyncMethod()
    {
        var test = $$"""
                     using MyAnalyzer.Sample;

                     class TestClass
                     {
                         void DoWork()
                         {
                             var ship = new Spaceship();
                             ship.SetSpeed(42);
                         }
                     }
                     """ + SpaceshipClass;

        await VerifyCS.VerifyAnalyzerAsync(test);
    }

    [Fact]
    public async Task DiagnosticAndFixInAsyncMethod()
    {
        var test = $$"""
                     using System.Threading.Tasks;
                     using MyAnalyzer.Sample;

                     class TestClass
                     {
                         async Task DoWork()
                         {
                             var ship = new Spaceship();
                             [|ship.SetSpeed(42)|];
                         }
                     }
                     """ + SpaceshipClass;

        var fixedCode = $$"""
                          using System.Threading.Tasks;
                          using MyAnalyzer.Sample;

                          class TestClass
                          {
                              async Task DoWork()
                              {
                                  var ship = new Spaceship();
                                  await ship.SetSpeedAsync(42);
                              }
                          }
                          """ + SpaceshipClass;

        await VerifyCS.VerifyCodeFixAsync(test, fixedCode);
    }
}