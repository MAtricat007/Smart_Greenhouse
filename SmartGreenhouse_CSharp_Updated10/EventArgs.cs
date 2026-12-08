namespace SmartGreenhouse;

/// <summary>Изменилось состояние оборудования теплицы (дверь, форточки, свет, обогреватель).</summary>
public sealed class EquipmentChangedEventArgs : EventArgs
{
    private readonly string _greenhouseName;
    private readonly EquipmentKind _equipment;
    private readonly bool _isOn;
    private readonly string _message;

    public EquipmentChangedEventArgs(string greenhouseName, EquipmentKind equipment, bool isOn, string message)
    {
        _greenhouseName = greenhouseName;
        _equipment = equipment;
        _isOn = isOn;
        _message = message;
    }

    public string GreenhouseName => _greenhouseName;
    public EquipmentKind Equipment => _equipment;
    public bool IsOn => _isOn;
    public string Message => _message;

    public string ToLogText() => $"{_greenhouseName}: {_message}";
}

/// <summary>Внутренняя температура вышла за допустимые пределы.</summary>
public sealed class CriticalTemperatureEventArgs : EventArgs
{
    private readonly string _greenhouseName;
    private readonly double _temperature;
    private readonly bool _tooHot;

    public CriticalTemperatureEventArgs(string greenhouseName, double temperature, bool tooHot)
    {
        _greenhouseName = greenhouseName;
        _temperature = temperature;
        _tooHot = tooHot;
    }

    public string GreenhouseName => _greenhouseName;
    public double Temperature => _temperature;
    public bool TooHot => _tooHot;

    public string ToLogText() =>
        $"ПРЕДУПРЕЖДЕНИЕ: {_greenhouseName}: критическая внутренняя температура {_temperature:F1} °C " +
        $"({(_tooHot ? "перегрев" : "переохлаждение")})";
}

/// <summary>Почва в теплице пересохла.</summary>
public sealed class SoilMoistureAlertEventArgs : EventArgs
{
    private readonly string _greenhouseName;
    private readonly double _moisture;

    public SoilMoistureAlertEventArgs(string greenhouseName, double moisture)
    {
        _greenhouseName = greenhouseName;
        _moisture = moisture;
    }

    public string GreenhouseName => _greenhouseName;
    public double Moisture => _moisture;

    public string ToLogText() =>
        $"ПРЕДУПРЕЖДЕНИЕ: {_greenhouseName}: почва пересохла (влажность {_moisture:F0}%), растениям нужен полив";
}

/// <summary>Капельный полив включился или выключился.</summary>
public sealed class IrrigationStateEventArgs : EventArgs
{
    private readonly string _greenhouseName;
    private readonly bool _isWorking;

    public IrrigationStateEventArgs(string greenhouseName, bool isWorking)
    {
        _greenhouseName = greenhouseName;
        _isWorking = isWorking;
    }

    public string GreenhouseName => _greenhouseName;
    public bool IsWorking => _isWorking;

    public string ToLogText() =>
        $"{_greenhouseName}: капельный полив {(_isWorking ? "включён" : "выключен")}";
}

/// <summary>Автоматика умной теплицы приняла решение изменить работу оборудования.</summary>
public sealed class AutomationDecisionEventArgs : EventArgs
{
    private readonly string _greenhouseName;
    private readonly string _decision;
    private readonly double _insideTemperature;

    public AutomationDecisionEventArgs(string greenhouseName, string decision, double insideTemperature)
    {
        _greenhouseName = greenhouseName;
        _decision = decision;
        _insideTemperature = insideTemperature;
    }

    public string GreenhouseName => _greenhouseName;
    public string Decision => _decision;
    public double InsideTemperature => _insideTemperature;

    public string ToStatusText(string timeText) =>
        $"Решение автоматики ({timeText}): {_decision}; внутри {_insideTemperature:F1} °C";
}

/// <summary>Во внешней среде сменилась погода.</summary>
public sealed class WeatherChangedEventArgs : EventArgs
{
    private readonly WeatherType _oldWeather;
    private readonly WeatherType _newWeather;
    private readonly int _dayNumber;

    public WeatherChangedEventArgs(WeatherType oldWeather, WeatherType newWeather, int dayNumber)
    {
        _oldWeather = oldWeather;
        _newWeather = newWeather;
        _dayNumber = dayNumber;
    }

    public WeatherType OldWeather => _oldWeather;
    public WeatherType NewWeather => _newWeather;
    public int DayNumber => _dayNumber;

    public string ToLogText() =>
        $"Погода изменилась: {DisplayNames.WeatherText(_oldWeather)} → {DisplayNames.WeatherText(_newWeather)}";
}

/// <summary>Наступила часть суток, важная для расписания работника (утро 06:00 или вечер 20:00).</summary>
public sealed class DayPartEventArgs : EventArgs
{
    private readonly DayPart _dayPart;
    private readonly int _dayNumber;
    private readonly bool _isManualJump;

    public DayPartEventArgs(DayPart dayPart, int dayNumber, bool isManualJump)
    {
        _dayPart = dayPart;
        _dayNumber = dayNumber;
        _isManualJump = isManualJump;
    }

    public DayPart DayPart => _dayPart;
    public int DayNumber => _dayNumber;
    public bool IsManualJump => _isManualJump;

    public string ToLogText() => _dayPart switch
    {
        DayPart.Morning when _isManualJump => "Переход к 06:00: работник обслуживает обычную теплицу",
        DayPart.Morning => $"Наступило утро дня {_dayNumber}: начинается обслуживание обычной теплицы",
        DayPart.Evening when _isManualJump => "Переход к 20:00: работник закрывает обычную теплицу",
        DayPart.Evening => $"Наступил вечер дня {_dayNumber} (20:00): работник закрывает обычную теплицу",
        _ => $"Наступила часть суток: {DisplayNames.DayPartText(_dayPart)}"
    };
}

/// <summary>Начало или завершение визита работника.</summary>
public sealed class WorkerVisitEventArgs : EventArgs
{
    private readonly VisitKind _kind;
    private readonly int _dayNumber;

    public WorkerVisitEventArgs(VisitKind kind, int dayNumber)
    {
        _kind = kind;
        _dayNumber = dayNumber;
    }

    public VisitKind Kind => _kind;
    public int DayNumber => _dayNumber;

    public string ToStartText() => _kind == VisitKind.Morning
        ? $"06:00 — работник вошёл в кадр справа (день {_dayNumber}) и направляется к обычной теплице"
        : $"20:00 — работник вернулся закрыть и выключить обычную теплицу (день {_dayNumber})";

    public string ToFinishText() => _kind == VisitKind.Morning
        ? "Работник ушёл за край экрана. Дверь и форточки оставлены открытыми до вечернего визита"
        : "Вечернее обслуживание завершено: форточки и дверь закрыты, оборудование выключено; работник ушёл за край экрана";
}

/// <summary>Работник выполнил конкретное действие у теплицы.</summary>
public sealed class WorkerActionEventArgs : EventArgs
{
    private readonly WorkerPhase _phase;
    private readonly string _message;

    public WorkerActionEventArgs(WorkerPhase phase, string message)
    {
        _phase = phase;
        _message = message;
    }

    public WorkerPhase Phase => _phase;
    public string Message => _message;

    public string ToLogText() => _message;
}
