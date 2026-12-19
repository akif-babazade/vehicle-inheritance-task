using System.Globalization;

namespace AbstractSealedPolymorphismOperator;

public class Vehicle
{
    private const int MinYear = 1886;

    public string Brand { get; }
    public string Model { get; }
    public int Year { get; }
    public double MileageKm { get; private set; }
    public bool IsRunning { get; private set; }

    public Vehicle(string brand, string model, int year)
    {
        if (string.IsNullOrWhiteSpace(brand))
            throw new ArgumentException("Brand boş ola bilməz.", nameof(brand));
        if (string.IsNullOrWhiteSpace(model))
            throw new ArgumentException("Model boş ola bilməz.", nameof(model));
        if (year < MinYear)
            throw new ArgumentOutOfRangeException(nameof(year), year, $"Year {MinYear}-dan kiçik ola bilməz.");

        Brand = brand;
        Model = model;
        Year = year;
        MileageKm = 0;
        IsRunning = false;
    }

    protected virtual string VehicleType => "Vehicle";

    public void StartEngine() => IsRunning = true;

    public void StopEngine() => IsRunning = false;

    public virtual void Drive(double km)
    {
        ValidateDrive(km);
        MileageKm += km;
    }

    public virtual void VehicleInfo()
    {
        Console.WriteLine($"Type: {VehicleType}");
        Console.WriteLine($"Brand: {Brand}");
        Console.WriteLine($"Model: {Model}");
        Console.WriteLine($"Year: {Year}");
        Console.WriteLine($"Mileage: {MileageKm.ToString("0.##", CultureInfo.InvariantCulture)} km");
        Console.WriteLine($"Running: {(IsRunning ? "Yes" : "No")}");
    }

    protected void ValidateDrive(double km)
    {
        if (!double.IsFinite(km) || km <= 0)
            throw new ArgumentOutOfRangeException(nameof(km), km, "km 0-dan böyük olmalıdır.");
        if (!IsRunning)
            throw new InvalidOperationException("Mühərrik işləmir. Əvvəlcə StartEngine() çağırın.");
    }
}
