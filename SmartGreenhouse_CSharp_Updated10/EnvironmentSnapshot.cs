namespace SmartGreenhouse;

/// <summary>Неизменяемый снимок внешних условий на текущий момент времени.</summary>
public sealed class EnvironmentSnapshot
{
    private readonly Season _season;
    private readonly int _dayNumber;
    private readonly double _hour;
    private readonly DayPart _dayPart;
    private readonly WeatherType _weather;
    private readonly double _outsideTemperature;
    private readonly double _outsideHumidity;

    public EnvironmentSnapshot(Season season, int dayNumber, double hour, DayPart dayPart,
        WeatherType weather, double outsideTemperature, double outsideHumidity)
    {
        _season = season;
        _dayNumber = dayNumber;
        _hour = hour;
        _dayPart = dayPart;
        _weather = weather;
        _outsideTemperature = outsideTemperature;
        _outsideHumidity = outsideHumidity;
    }

    public Season Season => _season;
    public int DayNumber => _dayNumber;
    public double Hour => _hour;
    public DayPart DayPart => _dayPart;
    public WeatherType Weather => _weather;
    public double OutsideTemperature => _outsideTemperature;
    public double OutsideHumidity => _outsideHumidity;

    public bool IsDaylight => _hour >= 6.0 && _hour < 18.0;
    public bool IsNight => _hour >= 20.0 || _hour < 5.0;

    public string FormatOutsideTemperature() => $"{_outsideTemperature:+0.0;-0.0;0.0} °C";
}
