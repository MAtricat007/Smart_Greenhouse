namespace SmartGreenhouse;

/// <summary>
/// Аварийная защита умной теплицы. Класс не вызывается из главного цикла: он подписывается на событие
/// CriticalTemperatureReached и, когда оно происходит, сам принимает меры – при перегреве открывает
/// форточки, при переохлаждении включает обогреватель.
/// </summary>
public sealed class EmergencyProtection
{
    private SmartGreenhouse? _greenhouse;
    private int _activationCount;
    private string _lastReaction = "аварийных ситуаций не было";

    /// <summary>Сколько раз защита срабатывала.</summary>
    public int ActivationCount => _activationCount;

    /// <summary>Текст последней принятой меры.</summary>
    public string LastReaction => _lastReaction;

    /// <summary>Подписка на событие критической температуры теплицы.</summary>
    public void ListenTo(SmartGreenhouse greenhouse)
    {
        StopListening();
        _greenhouse = greenhouse;
        _greenhouse.CriticalTemperatureReached += new CriticalTemperatureHandler(OnCriticalTemperature);
    }

    /// <summary>Отписка (оператор -=).</summary>
    public void StopListening()
    {
        if (_greenhouse == null) return;
        _greenhouse.CriticalTemperatureReached -= new CriticalTemperatureHandler(OnCriticalTemperature);
        _greenhouse = null;
    }

    /// <summary>Температура вышла за допустимые пределы – принимаются аварийные меры.</summary>
    private void OnCriticalTemperature(object? sender, CriticalTemperatureEventArgs e)
    {
        if (_greenhouse == null) return;

        _activationCount++;
        if (e.TooHot)
        {
            _greenhouse.OpenVent();
            _lastReaction = "перегрев – форточки открыты";
        }
        else
        {
            _greenhouse.TurnHeatingOn();
            _lastReaction = "переохлаждение – обогреватель включён";
        }
    }
}
