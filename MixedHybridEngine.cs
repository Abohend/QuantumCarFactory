namespace QuantumCarFactory;

public sealed class MixedHybridEngine : IEngine
{
    private const int ElectricThreshold = 50;

    private readonly GasolineEngine _gasEngine = new();
    private readonly ElectronicEngine _electronicEngine = new();
    private IEngine _activeEngine;

    public MixedHybridEngine()
    {
        _activeEngine = _electronicEngine;
    }

    public string Name => nameof(MixedHybridEngine);

    public int Speed => _activeEngine.Speed;

    public string ActiveEngineName => _activeEngine.Name;

    public void Increase()
    {
        _activeEngine.Increase();
    }

    public void Decrease()
    {
        _activeEngine.Decrease();
    }

    public void SyncToCarSpeed(int carSpeed)
    {
        _activeEngine = carSpeed < ElectricThreshold ? _electronicEngine : _gasEngine;
        _activeEngine.SyncToCarSpeed(carSpeed);

        if (ReferenceEquals(_activeEngine, _electronicEngine))
        {
            _gasEngine.SyncToCarSpeed(0);
        }
        else
        {
            _electronicEngine.SyncToCarSpeed(0);
        }
    }
}
