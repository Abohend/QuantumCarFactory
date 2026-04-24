namespace QuantumCarFactory;

public interface IEngine
{
    string Name { get; }
    int Speed { get; }
    void Increase();
    void Decrease();
    void SyncToCarSpeed(int carSpeed);
}
