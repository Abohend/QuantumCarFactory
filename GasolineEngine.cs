namespace QuantumCarFactory;

public sealed class GasolineEngine : IEngine
{
    public string Name => nameof(GasolineEngine);

    public int Speed { get; private set; }

    public void Increase()
    {
        Speed++;
    }

    public void Decrease()
    {
        if (Speed > 0)
        {
            Speed--;
        }
    }

    public void SyncToCarSpeed(int carSpeed)
    {
        Speed = Math.Max(0, carSpeed);
    }
}
