using System;
using System.Threading.Tasks;

namespace MyAnalyzer.Sample;

public class Spaceship
{
    public void SetSpeed(long speed)
    {
        if (speed > 299_792_458)
            throw new ArgumentOutOfRangeException(nameof(speed));
    }

    public async Task SetSpeedAsync(long speed)
    {
        SetSpeed(speed);
    }

}