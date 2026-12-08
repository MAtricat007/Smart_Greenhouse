namespace SmartGreenhouse;

/// <summary>
/// Физика теплообмена между улицей и теплицей. Класс принадлежит «внешнему миру»:
/// он читает наружные условия и через публичные методы теплицы меняет её показатели.
/// Сами теплицы о погоде и времени суток ничего не знают.
/// </summary>
public sealed class GreenhouseClimateModel
{
    private readonly double _closedExchange = 0.055;
    private readonly double _ventilatedExchange = 0.30;
    private readonly double _sunHeatingPerHour = 1.15;
    private readonly double _heaterPowerPerHour = 2.8;
    private readonly double _lampHeatPerHour = 0.12;
    private int _updatesCount;

    public double ClosedExchange => _closedExchange;
    public double VentilatedExchange => _ventilatedExchange;
    public double SunHeatingPerHour => _sunHeatingPerHour;
    public double HeaterPowerPerHour => _heaterPowerPerHour;
    public double LampHeatPerHour => _lampHeatPerHour;
    public int UpdatesCount => _updatesCount;

    public void Update(Greenhouse greenhouse, EnvironmentSnapshot outside, double elapsedHours)
    {
        if (elapsedHours <= 0) return;
        _updatesCount++;

        UpdateTemperature(greenhouse, outside, elapsedHours);
        UpdateAirHumidity(greenhouse, outside, elapsedHours);
        UpdateSoilMoisture(greenhouse, outside, elapsedHours);
    }

    private void UpdateTemperature(Greenhouse greenhouse, EnvironmentSnapshot outside, double elapsedHours)
    {
        double exchange = greenhouse.IsVentilated ? _ventilatedExchange : _closedExchange;
        double temperature = greenhouse.InsideTemperature;
        temperature += (outside.OutsideTemperature - temperature) * exchange * elapsedHours;

        if (outside.IsDaylight && outside.Weather == WeatherType.Sunny)
            temperature += _sunHeatingPerHour * elapsedHours; // Парниковый эффект в солнечный день.
        if (greenhouse.HeatingOn)
            temperature += _heaterPowerPerHour * elapsedHours;
        if (greenhouse.LightOn)
            temperature += _lampHeatPerHour * elapsedHours;

        greenhouse.SetInsideTemperature(temperature);
    }

    private static void UpdateAirHumidity(Greenhouse greenhouse, EnvironmentSnapshot outside, double elapsedHours)
    {
        double humidity = greenhouse.AirHumidity;
        if (greenhouse.IsVentilated)
            humidity += (outside.OutsideHumidity - humidity) * 0.22 * elapsedHours;
        else if (outside.Weather == WeatherType.Rain)
            humidity += 0.30 * elapsedHours;
        else
            humidity -= 0.10 * elapsedHours;

        greenhouse.SetAirHumidity(humidity);
    }

    private static void UpdateSoilMoisture(Greenhouse greenhouse, EnvironmentSnapshot outside, double elapsedHours)
    {
        bool summer = outside.Season == Season.Summer;
        double lossPerHour = outside.Weather switch
        {
            WeatherType.Rain => outside.IsDaylight ? 0.35 : 0.15,
            WeatherType.Snow => outside.IsDaylight ? 0.70 : 0.30,
            _ => outside.IsDaylight
                ? (summer ? 1.75 : 1.25)
                : (summer ? 0.60 : 0.35)
        };

        greenhouse.SetSoilMoisture(greenhouse.SoilMoisture - lossPerHour * elapsedHours);
    }
}
