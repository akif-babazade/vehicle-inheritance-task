using System.Globalization;

namespace AbstractSealedPolymorphismOperator;

public class ElectricCar : Vehicle
{
    public double BatteryCapacityKWh { get; }
    public double BatteryKWh { get; private set; }
    public double ConsumptionKWhPer100Km { get; }

    public ElectricCar(string brand, string model, int year,
        double batteryCapacityKWh, double consumptionKWhPer100Km, double initialBatteryKWh)
        : base(brand, model, year)
    {
        if (!double.IsFinite(batteryCapacityKWh) || batteryCapacityKWh <= 0)
            throw new ArgumentOutOfRangeException(nameof(batteryCapacityKWh), batteryCapacityKWh, "BatteryCapacityKWh 0-dan böyük olmalıdır.");
        if (!double.IsFinite(consumptionKWhPer100Km) || consumptionKWhPer100Km <= 0)
            throw new ArgumentOutOfRangeException(nameof(consumptionKWhPer100Km), consumptionKWhPer100Km, "ConsumptionKWhPer100Km 0-dan böyük olmalıdır.");
        if (!(initialBatteryKWh >= 0 && initialBatteryKWh <= batteryCapacityKWh))
            throw new ArgumentOutOfRangeException(nameof(initialBatteryKWh), initialBatteryKWh, "InitialBatteryKWh 0 ilə BatteryCapacityKWh arasında olmalıdır.");

        BatteryCapacityKWh = batteryCapacityKWh;
        ConsumptionKWhPer100Km = consumptionKWhPer100Km;
        BatteryKWh = initialBatteryKWh;
    }

    protected override string VehicleType => "ElectricCar";

    public void Charge(double kwh)
    {
        if (!double.IsFinite(kwh) || kwh <= 0)
            throw new ArgumentOutOfRangeException(nameof(kwh), kwh, "kwh 0-dan böyük olmalıdır.");
        if (BatteryKWh + kwh > BatteryCapacityKWh)
            throw new InvalidOperationException("Batareya tutumu aşılır.");

        BatteryKWh += kwh;
    }

    public override void Drive(double km)
    {
        ValidateDrive(km);

        double requiredKWh = (km / 100.0) * ConsumptionKWhPer100Km;
        if (BatteryKWh < requiredKWh)
            throw new InvalidOperationException("Batareya enerjisi kifayət deyil.");

        base.Drive(km);
        BatteryKWh -= requiredKWh;
    }

    public override void VehicleInfo()
    {
        base.VehicleInfo();
        Console.WriteLine($"Battery: {BatteryKWh.ToString("F1", CultureInfo.InvariantCulture)}kWh / {BatteryCapacityKWh.ToString("F1", CultureInfo.InvariantCulture)}kWh");
    }
}
