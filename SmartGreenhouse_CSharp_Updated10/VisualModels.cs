namespace SmartGreenhouse;

/// <summary>Визуальная модель форточек.</summary>
public sealed class VentWindow
{
    private int _angle;
    private bool _isOpen;

    public int Angle => _angle;
    public bool IsOpen => _isOpen;

    public void SetOpen(bool open)
    {
        _isOpen = open;
        _angle = open ? 55 : 0;
    }
}

/// <summary>Состояние двери и промежуточное значение анимации 0..1.</summary>
public sealed class DoorModel
{
    private double _progress;
    private bool _isOpen;

    public double Progress => _progress;
    public bool IsOpen => _isOpen;

    public void SetOpen(bool open) => _isOpen = open;

    public void AnimateStep(double step)
    {
        _progress = _isOpen ? Math.Min(1.0, _progress + step) : Math.Max(0.0, _progress - step);
    }
}

/// <summary>Растение, отображаемое в теплице.</summary>
public sealed class PlantModel
{
    private readonly string _name;
    private readonly int _x;
    private readonly int _y;
    private double _growth = 1.0;

    public PlantModel(string name, int x, int y)
    {
        _name = name;
        _x = x;
        _y = y;
    }

    public string Name => _name;
    public int X => _x;
    public int Y => _y;
    public double Growth => _growth;

    public void Grow() => _growth = Math.Min(1.25, _growth + 0.0008);
}

/// <summary>Всё, что нужно для отрисовки одной теплицы: форточки, дверь, растения и анимация.</summary>
public sealed class GreenhouseVisual
{
    private readonly VentWindow _vent = new();
    private readonly DoorModel _door = new();
    private readonly List<PlantModel> _plants = new();
    private double _ventProgress;
    private bool _dripVisible;
    private Greenhouse? _greenhouse;

    public VentWindow Vent => _vent;
    public DoorModel Door => _door;
    public List<PlantModel> Plants => _plants;
    public double VentProgress => _ventProgress;

    /// <summary>Нужно ли рисовать капли системы полива.</summary>
    public bool IsDripVisible => _dripVisible;

    /// <summary>Приводит визуальное положение двери и форточек в соответствие с состоянием теплицы.</summary>
    /// <summary>
    /// Подписка визуальной модели на события теплицы: при изменении оборудования и полива
    /// она сама обновляет положение двери и форточек и показ капель.
    /// </summary>
    public void ListenTo(Greenhouse greenhouse)
    {
        StopListening();
        _greenhouse = greenhouse;
        _greenhouse.EquipmentChanged += new EquipmentChangedHandler(OnEquipmentChanged);
        _greenhouse.DripIrrigation.StateChanged += new IrrigationStateChangedHandler(OnIrrigationStateChanged);
    }

    /// <summary>Отписка от событий теплицы (оператор -=).</summary>
    public void StopListening()
    {
        if (_greenhouse == null) return;
        _greenhouse.EquipmentChanged -= new EquipmentChangedHandler(OnEquipmentChanged);
        _greenhouse.DripIrrigation.StateChanged -= new IrrigationStateChangedHandler(OnIrrigationStateChanged);
        _greenhouse = null;
    }

    /// <summary>Изменилось оборудование – дверь и форточки на картинке открываются или закрываются.</summary>
    private void OnEquipmentChanged(object? sender, EquipmentChangedEventArgs e)
    {
        if (e.Equipment == EquipmentKind.Vent) _vent.SetOpen(e.IsOn);
        else if (e.Equipment == EquipmentKind.Door) _door.SetOpen(e.IsOn);
    }

    /// <summary>Капельный полив включился или выключился – капли появляются или исчезают.</summary>
    private void OnIrrigationStateChanged(object? sender, IrrigationStateEventArgs e) => _dripVisible = e.IsWorking;

    public void GrowPlants()
    {
        foreach (PlantModel plant in _plants) plant.Grow();
    }

    /// <summary>Плавно двигает форточки к целевому положению (открыты/закрыты).</summary>
    public void AnimateVent(double step)
    {
        double target = _vent.IsOpen ? 1.0 : 0.0;
        if (_ventProgress < target) _ventProgress = Math.Min(target, _ventProgress + step);
        else if (_ventProgress > target) _ventProgress = Math.Max(target, _ventProgress - step);
    }
}
