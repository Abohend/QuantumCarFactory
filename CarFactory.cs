namespace QuantumCarFactory;

public sealed class CarFactory
{
    public Car CreateCar(EngineType engineType)
    {
        return new Car(CreateEngine(engineType));
    }

    public void ReplaceEngine(Car car, EngineType engineType)
    {
        car.ReplaceEngine(CreateEngine(engineType));
    }

    private static IEngine CreateEngine(EngineType engineType)
    {
        return engineType switch
        {
            EngineType.Gasoline => new GasolineEngine(),
            EngineType.Electronic => new ElectronicEngine(),
            EngineType.MixedHybrid => new MixedHybridEngine(),
            _ => throw new ArgumentOutOfRangeException(nameof(engineType), engineType, "Unsupported engine type.")
        };
    }
}
