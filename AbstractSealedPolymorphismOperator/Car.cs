using System.Globalization;

namespace AbstractSealedPolymorphismOperator;

public class Car : Vehicle
{
    public double FuelCapacityLiters { get; }
    public double FuelLiters { get; private set; }
    public double FuelConsumptionPer100Km { get; }

    public Car(string brand, string model, int year,
        double fuelCapacityLiters, double fuelConsumptionPer100Km, double initialFuelLiters)
        : base(brand, model, year)
    {
        if (!double.IsFinite(fuelCapacityLiters) || fuelCapacityLiters <= 0)
            throw new ArgumentOutOfRangeException(nameof(fuelCapacityLiters), fuelCapacityLiters, "FuelCapacityLiters 0-dan böyük olmalıdır.");
        if (!double.IsFinite(fuelConsumptionPer100Km) || fuelConsumptionPer100Km <= 0)
            throw new ArgumentOutOfRangeException(nameof(fuelConsumptionPer100Km), fuelConsumptionPer100Km, "FuelConsumptionPer100Km 0-dan böyük olmalıdır.");
        if (!(initialFuelLiters >= 0 && initialFuelLiters <= fuelCapacityLiters))
            throw new ArgumentOutOfRangeException(nameof(initialFuelLiters), initialFuelLiters, "InitialFuelLiters 0 ilə FuelCapacityLiters arasında olmalıdır.");

        FuelCapacityLiters = fuelCapacityLiters;
        FuelConsumptionPer100Km = fuelConsumptionPer100Km;
        FuelLiters = initialFuelLiters;
    }

    protected override string VehicleType => "Car";

    public void Refuel(double liters)
    {
        if (!double.IsFinite(liters) || liters <= 0)
            throw new ArgumentOutOfRangeException(nameof(liters), liters, "liters 0-dan böyük olmalıdır.");
        if (FuelLiters + liters > FuelCapacityLiters)
            throw new InvalidOperationException("Yanacaq tutumu aşılır.");

        FuelLiters += liters;
    }

    public override void Drive(double km)
    {
        ValidateDrive(km);

        double requiredLiters = (km / 100.0) * FuelConsumptionPer100Km;
        if (FuelLiters < requiredLiters)
            throw new InvalidOperationException("Yanacaq kifayət deyil.");

        base.Drive(km);
        FuelLiters -= requiredLiters;
    }

    public override void VehicleInfo()
    {
        base.VehicleInfo();
        Console.WriteLine($"Fuel: {FuelLiters.ToString("F1", CultureInfo.InvariantCulture)}L / {FuelCapacityLiters.ToString("F1", CultureInfo.InvariantCulture)}L");
    }
}
