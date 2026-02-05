// ReSharper disable UnusedType.Global
// ReSharper disable UnusedMember.Global

using System.Threading.Tasks;

namespace MyAnalyzer.Sample;

// If you don't see warnings, build the Analyzers Project.

public class Examples
{
    public class MyCompanyClass // Try to apply quick fix using the IDE.
    {
    }

    public void ToStars()
    {
        var spaceship = new Spaceship();
        spaceship.SetSpeed(300000000); // Invalid value, it should be highlighted.
        spaceship.SetSpeed(42);
    }

    public async Task ToStarsAsync()
    {
        var spaceship = new Spaceship();
        await spaceship.SetSpeedAsync(42);
    }
}