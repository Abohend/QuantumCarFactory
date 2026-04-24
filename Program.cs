using QuantumCarFactory;

var factory = new CarFactory();

Console.WriteLine("=== Gasoline Car Demo ===");
var gasolineCar = factory.CreateCar(EngineType.Gasoline);
DemonstrateBasicDrive(gasolineCar);

Console.WriteLine();
Console.WriteLine("=== Electronic Car Demo ===");
var electronicCar = factory.CreateCar(EngineType.Electronic);
DemonstrateBasicDrive(electronicCar);

Console.WriteLine();
Console.WriteLine("=== Mixed Hybrid Car Demo ===");
var hybridCar = factory.CreateCar(EngineType.MixedHybrid);
DemonstrateHybridDrive(hybridCar);

Console.WriteLine();
Console.WriteLine("=== Engine Replacement Demo ===");
DemonstrateEngineReplacement(factory);

static void DemonstrateBasicDrive(Car car)
{
    car.Start();
    PrintStatus(car, "Start");

    car.Accelerate();
    PrintStatus(car, "Accelerate");

    car.Accelerate();
    PrintStatus(car, "Accelerate");

    car.Brake();
    PrintStatus(car, "Brake");

    car.Stop();
    PrintStatus(car, "Stop");
}

static void DemonstrateHybridDrive(Car car)
{
    car.Start();
    PrintStatus(car, "Start");

    car.Accelerate(); // 20 => electric
    PrintStatus(car, "Accelerate to 20");

    car.Accelerate(); // 40 => electric
    PrintStatus(car, "Accelerate to 40");

    car.Accelerate(); // 60 => switch to gas
    PrintStatus(car, "Accelerate to 60");

    car.Brake(); // 40 => switch back to electric
    PrintStatus(car, "Brake to 40");

    car.Stop();
    PrintStatus(car, "Stop");
}

static void DemonstrateEngineReplacement(CarFactory factory)
{
    var car = factory.CreateCar(EngineType.Gasoline);
    car.Start();
    car.Accelerate();
    car.Accelerate();
    PrintStatus(car, "Before replacement");

    factory.ReplaceEngine(car, EngineType.MixedHybrid);
    PrintStatus(car, "After replacing with MixedHybrid");

    car.Accelerate();
    PrintStatus(car, "Accelerate after replacement");

    car.Stop();
    PrintStatus(car, "Stop");
}

static void PrintStatus(Car car, string operation)
{
    var activeEngineInfo = car.Engine is MixedHybridEngine mixed
        ? $" | ActiveSubEngine={mixed.ActiveEngineName}"
        : string.Empty;

    Console.WriteLine(
        $"{operation,-30} CarSpeed={car.Speed,3} km/h | Engine={car.Engine.Name,-18} | EngineSpeed={car.Engine.Speed,3} km/h{activeEngineInfo}");
}
