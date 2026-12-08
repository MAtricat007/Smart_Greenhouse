namespace SmartGreenhouse;

/// <summary>Капельный полив — внутреннее оборудование теплицы.</summary>
public sealed class DripIrrigationSystem
{
    private readonly string _ownerName;
    private readonly double _soilMoisturePerHour;
    private bool _isWorking;
    private Greenhouse? _watchedGreenhouse;
    private double _totalSupplied;

    public DripIrrigationSystem(string ownerName, double soilMoisturePerHour = 18.0)
    {
        _ownerName = ownerName;
        _soilMoisturePerHour = soilMoisturePerHour;
    }

    /// <summary>Явно объявленное событие: полив включился или выключился.</summary>
    public event IrrigationStateChangedHandler? StateChanged;

    public string OwnerName => _ownerName;
    public bool IsWorking => _isWorking;
    public double SoilMoisturePerHour => _soilMoisturePerHour;
    public double TotalSupplied => _totalSupplied;

    public void TurnOn()
    {
        if (_isWorking) return;
        _isWorking = true;
        StateChanged?.Invoke(this, new IrrigationStateEventArgs(_ownerName, true));
    }

    public void TurnOff()
    {
        if (!_isWorking) return;
        _isWorking = false;
        StateChanged?.Invoke(this, new IrrigationStateEventArgs(_ownerName, false));
    }

    /// <summary>Возвращает, на сколько процентов система увлажнила почву за указанное время.</summary>
    /// <summary>
    /// Подписка системы полива на сигнал датчика влажности теплицы: при пересыхании почвы
    /// система включается сама (используется в умной теплице).
    /// </summary>
    public void ListenTo(Greenhouse greenhouse)
    {
        StopListening();
        _watchedGreenhouse = greenhouse;
        _watchedGreenhouse.SoilTooDry += new SoilMoistureAlertHandler(OnSoilTooDry);
    }

    /// <summary>Отписка от события теплицы (оператор -=).</summary>
    public void StopListening()
    {
        if (_watchedGreenhouse == null) return;
        _watchedGreenhouse.SoilTooDry -= new SoilMoistureAlertHandler(OnSoilTooDry);
        _watchedGreenhouse = null;
    }

    /// <summary>Почва пересохла – система капельного полива включается.</summary>
    private void OnSoilTooDry(object? sender, SoilMoistureAlertEventArgs e) => TurnOn();

    public double Supply(double elapsedHours)
    {
        if (!_isWorking || elapsedHours <= 0) return 0.0;
        double amount = _soilMoisturePerHour * elapsedHours;
        _totalSupplied += amount;
        return amount;
    }
}
