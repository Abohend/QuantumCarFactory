namespace QuantumCarFactory;

public sealed class Car
{
    private const int SpeedStep = 20;
    private const int MaxSpeed = 200;

    public Car(IEngine engine)
    {
        Engine = engine;
    }

    public IEngine Engine { get; private set; }

    public int Speed { get; private set; }

    public bool IsStarted { get; private set; }

    public void Start()
    {
        IsStarted = true;
        Speed = 0;
        Engine.SyncToCarSpeed(Speed);
    }

    public void Stop()
    {
        while (Speed > 0)
        {
            Brake();
        }

        IsStarted = false;
        Engine.SyncToCarSpeed(Speed);
    }

    public void Accelerate()
    {
        if (!IsStarted)
        {
            return;
        }

        var targetSpeed = Math.Min(MaxSpeed, Speed + SpeedStep);
        SetSpeed(targetSpeed);
    }

    public void Brake()
    {
        var targetSpeed = Math.Max(0, Speed - SpeedStep);
        SetSpeed(targetSpeed);
    }

    public void ReplaceEngine(IEngine newEngine)
    {
        Engine = newEngine;
        Engine.SyncToCarSpeed(Speed);
    }

    private void SetSpeed(int targetSpeed)
    {
        if (targetSpeed == Speed)
        {
            return;
        }

        while (Engine.Speed < targetSpeed)
        {
            Engine.Increase();
        }

        while (Engine.Speed > targetSpeed)
        {
            Engine.Decrease();
        }

        Speed = targetSpeed;
        Engine.SyncToCarSpeed(Speed);
    }
}
