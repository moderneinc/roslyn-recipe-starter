package com.openrewrite.roslyn.recipe;

import com.openrewrite.roslyn.recipe.andrewstakhov.myanalyzer.UseSetSpeedAsyncMD0001;
import org.junit.jupiter.api.Test;
import org.openrewrite.test.RecipeSpec;
import org.openrewrite.test.RewriteTest;
import org.openrewrite.test.TypeValidation;

import static org.openrewrite.test.SourceSpecs.text;
import static org.openrewrite.xml.Assertions.xml;

public class UseAsyncTest implements RewriteTest {

    @Override
    public void defaults(RecipeSpec spec) {
        spec
          .recipe(new UseSetSpeedAsyncMD0001())
          .typeValidationOptions(TypeValidation.builder()
            .immutableExecutionContext(false).build());
    }

    @Test
    public void runRecipe() {
        rewriteRun(
          text(
            """
              Microsoft Visual Studio Solution File, Format Version 12.00
              Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "RoslynSample", "RoslynSample.csproj", "{81D4529D-02A5-4A2F-B8F3-261D2E365A73}"
              EndProject
              Global
                  GlobalSection(SolutionConfigurationPlatforms) = preSolution
                      Debug|Any CPU = Debug|Any CPU
                      Release|Any CPU = Release|Any CPU
                  EndGlobalSection
                  GlobalSection(ProjectConfigurationPlatforms) = postSolution
                      {81D4529D-02A5-4A2F-B8F3-261D2E365A73}.Debug|Any CPU.ActiveCfg = Debug|Any CPU
                      {81D4529D-02A5-4A2F-B8F3-261D2E365A73}.Debug|Any CPU.Build.0 = Debug|Any CPU
                      {81D4529D-02A5-4A2F-B8F3-261D2E365A73}.Release|Any CPU.ActiveCfg = Release|Any CPU
                      {81D4529D-02A5-4A2F-B8F3-261D2E365A73}.Release|Any CPU.Build.0 = Release|Any CPU
                  EndGlobalSection
              EndGlobal
              """,
            spec -> spec.path("Test.sln")
          ),
          text("""
            root = true

            [*]
            charset = utf-8
            end_of_line = lf
            """,
          spec -> spec.path(".editorconfig")),
          xml(
            //language=xml
            """
              <Project Sdk="Microsoft.NET.Sdk">
                  <PropertyGroup>
                      <TargetFramework>net9.0</TargetFramework>
                      <ImplicitUsings>enable</ImplicitUsings>
                      <Nullable>enable</Nullable>
                  </PropertyGroup>
              </Project>
              """,
            spec -> spec.path("RoslynSample.csproj")
          ),
          text("""
                namespace MyAnalyzer.Sample
                {
                    public class Spaceship
                    {
                        public void SetSpeed(long speed) {}
                        public System.Threading.Tasks.Task SetSpeedAsync(long speed) => System.Threading.Tasks.Task.CompletedTask;
                    }
                }
                """,
            spec -> spec.path("Spaceship.cs")),
          text(
            """
             using System.Threading.Tasks;
             using MyAnalyzer.Sample;

             class TestClass
             {
                 async Task DoWork()
                 {
                     var ship = new Spaceship();
                     ship.SetSpeed(42);
                 }
             }
             """,
            """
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
              """,
            spec -> spec.path("Sample.cs")));

    }
}
