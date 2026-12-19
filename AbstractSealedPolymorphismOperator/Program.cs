using AbstractSealedPolymorphismOperator;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// ---------- Car ----------
Console.WriteLine("=== Car ===");
Car car = new Car("Toyota", "Corolla", 2018, 50, 7.5, 20);
car.VehicleInfo();

car.StartEngine();
car.Drive(100);          // 7.5L sərf olunur
car.Refuel(10);
car.StopEngine();
Console.WriteLine();
car.VehicleInfo();

// ---------- ElectricCar (polymorphism) ----------
Console.WriteLine();
Console.WriteLine("=== ElectricCar (Vehicle referansı ilə) ===");
Vehicle v = new ElectricCar("Tesla", "Model 3", 2022, 60, 15, 30);
v.StartEngine();
v.Drive(120);            // ElectricCar.Drive() çağırılır, 18 kWh sərf olunur
v.VehicleInfo();

ElectricCar ev = (ElectricCar)v;
ev.Charge(20);
v.StopEngine();
Console.WriteLine();
v.VehicleInfo();

// ---------- Xəta halları ----------
Console.WriteLine();
Console.WriteLine("=== Xəta halları ===");

Test("Year < 1886", () => new Vehicle("Ford", "T", 1800));
Test("Boş brand", () => new Vehicle(" ", "T", 1920));
Test("FuelCapacity <= 0", () => new Car("BMW", "X5", 2020, 0, 8, 0));
Test("FuelConsumption <= 0", () => new Car("BMW", "X5", 2020, 60, 0, 10));
Test("InitialFuel > capacity", () => new Car("BMW", "X5", 2020, 60, 8, 70));
Test("BatteryCapacity <= 0", () => new ElectricCar("Tesla", "S", 2021, -5, 15, 0));
Test("InitialBattery < 0", () => new ElectricCar("Tesla", "S", 2021, 60, 15, -1));

Test("Mühərrik söndürülü ikən Drive", () => car.Drive(10));
car.StartEngine();
Test("Drive(km <= 0)", () => car.Drive(0));
Test("Yanacaq çatmır", () => car.Drive(1000));
Test("Refuel(liters <= 0)", () => car.Refuel(-5));
Test("Refuel tutumu aşır", () => car.Refuel(100));

Test("Charge(kwh <= 0)", () => ev.Charge(0));
Test("Charge tutumu aşır", () => ev.Charge(100));
ev.StartEngine();
Test("Enerji çatmır", () => ev.Drive(1000));

static void Test(string title, Action action)
{
    try
    {
        action();
        Console.WriteLine($"[OK]   {title}: xəta baş vermədi");
    }
    catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
    {
        Console.WriteLine($"[XƏTA] {title}: {ex.Message.Split('\n')[0]}");
    }
}
