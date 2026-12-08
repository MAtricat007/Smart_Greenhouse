namespace SmartGreenhouse;

/// <summary>
/// Модель внешней среды. Только этот класс отвечает за календарь симуляции,
/// выбранный сезон, погоду, температуру и влажность снаружи теплиц.
/// </summary>
public sealed class EnvironmentSimulator
{
    private const double MinutesPerDay = 1440.0;
    private const double WeatherBlockMinutes = 360.0;
    private const double MorningMinute = 360.0;   // 06:00
    private const double EveningMinute = 1200.0;  // 20:00

    private readonly Random _random = new();
    private readonly Season _season;
    private double _totalMinutes = 5 * 60 + 45; // Старт незадолго до утреннего визита работника.
    private int _weatherBlock;
    private WeatherType _weather;


    public EnvironmentSimulator(Season season)
    {
        _season = season;
        _weatherBlock = (int)(_totalMinutes / WeatherBlockMinutes);
        _weather = ChooseWeather();
    }

    // ---------- События (объявлены явно, простые события без контейнера) ----------

    public event WeatherChangedHandler? WeatherChanged;

    public event DayPartStartedHandler? MorningStarted;

    public event DayPartStartedHandler? EveningStarted;

    // ---------- Свойства ----------

    public Season Season => _season;
    public WeatherType Weather => _weather;
    public int DayNumber => (int)Math.Floor(_totalMinutes / MinutesPerDay) + 1;
    public double MinutesOfDay => _totalMinutes % MinutesPerDay;
    public double Hour => MinutesOfDay / 60.0;
    public string TimeText => $"{(int)(MinutesOfDay / 60):00}:{(int)(MinutesOfDay % 60):00}";
    public EnvironmentSnapshot Current => CreateSnapshot();

    // ---------- Методы ----------

    /// <summary>Продвигает часы симуляции и генерирует события смены погоды, утра и вечера.</summary>
    public void Advance(double minutes)
    {
        if (minutes <= 0) return;

        double oldTotal = _totalMinutes;
        _totalMinutes += minutes;
        UpdateWeatherBlock();

        // Проверяем пересечения 06:00 и 20:00, даже если шаг симуляции перескочил через границу.
        long firstDay = (long)Math.Floor(oldTotal / MinutesPerDay);
        long lastDay = (long)Math.Floor(_totalMinutes / MinutesPerDay);
        for (long day = firstDay; day <= lastDay; day++)
        {
            double morningBoundary = day * MinutesPerDay + MorningMinute;
            if (morningBoundary > oldTotal && morningBoundary <= _totalMinutes)
                RaiseMorning((int)day + 1, false);

            double eveningBoundary = day * MinutesPerDay + EveningMinute;
            if (eveningBoundary > oldTotal && eveningBoundary <= _totalMinutes)
                RaiseEvening((int)day + 1, false);
        }
    }

    /// <summary>Устанавливает время на текущих модельных сутках. При перемещении вперёд через 06:00 или 20:00 наступает утро или вечер.</summary>
    public void SetTimeOfDay(int minutesOfDay)
    {
        int previousMinute = (int)MinutesOfDay;
        int clamped = Math.Clamp(minutesOfDay, 0, 1439);
        double dayStart = Math.Floor(_totalMinutes / MinutesPerDay) * MinutesPerDay;
        _totalMinutes = dayStart + clamped;
        UpdateWeatherBlock();

        // Если пользователь перескакивает сразу к вечеру, наступает именно вечер,
        // а не утро и вечер одновременно. При движении времени назад события не повторяются.
        if (clamped > previousMinute && clamped >= 20 * 60 && previousMinute < 20 * 60)
            RaiseEvening(DayNumber, true);
        else if (clamped > previousMinute && clamped >= 6 * 60 && previousMinute < 6 * 60)
            RaiseMorning(DayNumber, true);
    }

    private void UpdateWeatherBlock()
    {
        int newBlock = (int)(_totalMinutes / WeatherBlockMinutes);
        if (newBlock == _weatherBlock) return;

        WeatherType oldWeather = _weather;
        _weatherBlock = newBlock;
        _weather = ChooseWeather();
        if (_weather != oldWeather)
            WeatherChanged?.Invoke(this, new WeatherChangedEventArgs(oldWeather, _weather, DayNumber));
    }

    private void RaiseMorning(int dayNumber, bool manualJump) =>
        MorningStarted?.Invoke(this, new DayPartEventArgs(DayPart.Morning, dayNumber, manualJump));

    private void RaiseEvening(int dayNumber, bool manualJump) =>
        EveningStarted?.Invoke(this, new DayPartEventArgs(DayPart.Evening, dayNumber, manualJump));

    private EnvironmentSnapshot CreateSnapshot()
    {
        double hour = Hour;
        DayPart part = hour >= 6.0 && hour < 12.0 ? DayPart.Morning
            : hour >= 12.0 && hour < 18.0 ? DayPart.Day
            : hour >= 18.0 && hour < 23.0 ? DayPart.Evening
            : DayPart.Night;

        bool daylight = hour >= 6.0 && hour < 18.0;
        double temperature = _season switch
        {
            Season.Spring or Season.Autumn => daylight ? 10.0 : 0.0,
            Season.Summer => daylight ? 30.0 : 15.0,
            _ => daylight ? -10.0 : -15.0
        };

        // По условию задания снегопад снижает наружную температуру ещё на 5 °C.
        if (_season == Season.Winter && _weather == WeatherType.Snow)
            temperature -= 5.0;

        double humidity = _weather switch
        {
            WeatherType.Rain => 92.0,
            WeatherType.Snow => 76.0,
            _ => 42.0
        };

        return new EnvironmentSnapshot(_season, DayNumber, hour, part, _weather, temperature, humidity);
    }

    private WeatherType ChooseWeather()
    {
        double roll = _random.NextDouble();
        return _season switch
        {
            Season.Spring or Season.Autumn => roll < 0.68 ? WeatherType.Rain : WeatherType.Sunny,
            Season.Summer => roll < 0.12 ? WeatherType.Rain : WeatherType.Sunny,
            // Зимой осадки могут быть только снегом — дождь не генерируется.
            _ => roll < 0.32 ? WeatherType.Snow : WeatherType.Sunny
        };
    }
}
