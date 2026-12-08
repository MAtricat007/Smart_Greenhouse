
namespace SmartGreenhouse;

public sealed class SmartGreenhouse : Greenhouse
{
    private const double MinTargetTemperature = 5.0;
    private const double MaxTargetTemperature = 35.0;

    private double _targetTemperature = 21.0;
    private EnvironmentSimulator? _environment;

    public SmartGreenhouse(string name) : base(name)
    {
        // Система полива умной теплицы сама реагирует на сигнал датчика влажности почвы.
        DripIrrigation.ListenTo(this);
    }

    public event AutomationDecisionHandler? AutomationDecisionMade;

    public double TargetTemperature
    {
        get { return _targetTemperature; }
        set { _targetTemperature = Math.Clamp(value, MinTargetTemperature, MaxTargetTemperature); }
    }

    public int PlantCount { get; } = 8;
    public string LastDecision { get; private set; } = "решений ещё не принималось";

    public override void ConfigureForSeason(Season season)
    {
        base.ConfigureForSeason(season);

        TargetTemperature = season switch
        {
            Season.Winter => 20.0,
            Season.Summer => 26.0,
            Season.Spring => 22.0,
            Season.Autumn => 21.0,
            _ => 21.0
        };

        MakeDecision($"сезон {DisplayNames.SeasonText(season)} — целевая температура {TargetTemperature:F0} °C");
    }

    public override void ControlClimate(EnvironmentSnapshot outside)
    {
        ControlLight(outside);
        ControlHeating();
        ControlVentilation(outside);
        ControlIrrigation();
    }

    /// <summary>
    /// Подписка умной теплицы на событие смены погоды: автоматика реагирует сразу,
    /// не дожидаясь очередного шага моделирования (например, закрывает форточки при дожде).
    /// </summary>
    public void ListenTo(EnvironmentSimulator environment)
    {
        StopListening();
        _environment = environment;
        _environment.WeatherChanged += new WeatherChangedHandler(OnWeatherChanged);
    }

    /// <summary>Отписка от событий среды и от сигналов датчика (оператор -=).</summary>
    public void StopListening()
    {
        if (_environment != null)
        {
            _environment.WeatherChanged -= new WeatherChangedHandler(OnWeatherChanged);
            _environment = null;
        }
        DripIrrigation.StopListening();
    }

    /// <summary>Погода изменилась – автоматика заново оценивает условия.</summary>
    private void OnWeatherChanged(object? sender, WeatherChangedEventArgs e)
    {
        if (sender is EnvironmentSimulator environment)
            ControlClimate(environment.Current);
    }

    private void ControlLight(EnvironmentSnapshot outside)
    {
        if (!outside.IsDaylight && !LightOn)
        {
            TurnLightOn();
            MakeDecision("на улице темно — включаю искусственное освещение");
        }
        else if (outside.IsDaylight && LightOn)
        {
            TurnLightOff();
            MakeDecision("снаружи светло — выключаю искусственное освещение");
        }
    }

    private void ControlHeating()
    {
        if (InsideTemperature < _targetTemperature - 0.6 && !HeatingOn)
        {
            TurnHeatingOn();
            MakeDecision("температура ниже целевой — включаю обогреватель");
        }
        else if (InsideTemperature > _targetTemperature + 0.5 && HeatingOn)
        {
            TurnHeatingOff();
            MakeDecision("температура выше целевой — выключаю обогреватель");
        }
    }

    private void ControlVentilation(EnvironmentSnapshot outside)
    {
        bool tooHot = InsideTemperature > _targetTemperature + 2.0;
        bool precipitation = outside.Weather == WeatherType.Rain || outside.Weather == WeatherType.Snow;

        if (outside.IsDaylight && outside.Weather == WeatherType.Sunny && tooHot)
        {
            if (VentOpen) return;
            OpenVent();
            MakeDecision("в теплице жарко, а снаружи ясный день — открываю форточки");
        }
        else if (!outside.IsDaylight || precipitation || InsideTemperature < _targetTemperature + 0.3)
        {
            if (!VentOpen) return;
            CloseVent();
            string reason = !outside.IsDaylight ? "наступила ночь"
                : precipitation ? "снаружи осадки"
                : "в теплице уже не жарко";
            MakeDecision($"{reason} — закрываю форточки");
        }
    }

    private void ControlIrrigation()
    {
        if (SoilMoisture < 38.0 && !IrrigationWorking)
        {
            StartIrrigation();
            MakeDecision("почва подсохла — включаю капельный полив");
        }
        else if (SoilMoisture >= 76.0 && IrrigationWorking)
        {
            StopIrrigation();
            MakeDecision("почва достаточно увлажнена — выключаю капельный полив");
        }
    }

    private void MakeDecision(string decision)
    {
        LastDecision = decision;
        AutomationDecisionMade?.Invoke(this, new AutomationDecisionEventArgs(Name, decision, InsideTemperature));
    }

    public string Describe() =>
        $"{Name} (автоматика, цель {_targetTemperature:F0} °C, растений: {PlantCount})";
}
