public class WeatherStation
{
    private Reading reading;
    private List<DateTime> recordDates = new List<DateTime>();
    private List<decimal> temperatures = new List<decimal>();

    public void AcceptReading(Reading reading)
    {
        this.reading = reading;
        recordDates.Add(DateTime.Now);
        temperatures.Add(reading.Temperature);
    }

    public void ClearAll()
    {
        reading = new Reading();
        recordDates.Clear();
        temperatures.Clear();
    }

    public decimal LatestTemperature => reading.Temperature;

    public decimal LatestPressure =>  reading.Pressure;

    public decimal LatestRainfall =>  reading.Rainfall;

    public bool HasHistory => recordDates.Count > 1;

    public Outlook ShortTermOutlook =>
    reading.Equals(new Reading())
        ? throw new ArgumentException()
        : (reading.Pressure, reading.Temperature) switch
        {
            (< 10m, < 30m) => Outlook.Cool,
            (_, > 50m) => Outlook.Good,
            _ => Outlook.Warm
        };

   public Outlook LongTermOutlook =>
    (reading.WindDirection, reading.Temperature) switch
    {
        (WindDirection.Southerly, _) => Outlook.Good,
        (WindDirection.Easterly, > 20m) => Outlook.Good,
        (WindDirection.Northerly, _) => Outlook.Cool,
        (WindDirection.Easterly, <= 20m) => Outlook.Warm,
        (WindDirection.Westerly, _) => Outlook.Rainy,
        _ => throw new ArgumentException()
    };

    public State RunSelfTest() =>
    reading.Equals(new Reading()) ? State.Bad : State.Good;
}

public struct Reading
{
    public decimal Temperature { get; }
    public decimal Pressure { get; }
    public decimal Rainfall { get; }
    public WindDirection WindDirection { get; }

    public Reading(decimal temperature, decimal pressure,
        decimal rainfall, WindDirection windDirection)
    {
        Temperature = temperature;
        Pressure = pressure;
        Rainfall = rainfall;
        WindDirection = windDirection;
    }
}

public enum State
{
    Good,
    Bad
}

public enum Outlook
{
    Cool,
    Rainy,
    Warm,
    Good
}

public enum WindDirection
{
    Unknown,
    Northerly,
    Easterly,
    Southerly,
    Westerly
}
