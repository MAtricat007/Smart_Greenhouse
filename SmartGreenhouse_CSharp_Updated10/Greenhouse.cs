namespace SmartGreenhouse;

public class Greenhouse
{
    private const double CriticalColdTemperature = 5.0;
    private const double CriticalHotTemperature = 38.0;
    private const double DrySoilThreshold = 25.0;
    private const double DrySoilRecoveryThreshold = 35.0;
    private const double OverwateringThreshold = 96.0;


    public Greenhouse(string name)
    {
        Name = string.IsNullOrWhiteSpace(name) ? "Теплица" : name;
        DripIrrigation = new DripIrrigationSystem(Name);
    }

    public event EquipmentChangedHandler? EquipmentChanged;

    public event CriticalTemperatureHandler? CriticalTemperatureReached;

    public event SoilMoistureAlertHandler? SoilTooDry;

    public string Name { get; }
    public DripIrrigationSystem DripIrrigation { get; }
    public double InsideTemperature { get; private set; } = 18.0;
    public double AirHumidity { get; private set; } = 58.0;
    public double SoilMoisture { get; private set; } = 62.0;
    public bool VentOpen { get; private set; }
    public bool DoorOpen { get; private set; }
    public bool LightOn { get; private set; }
    public bool HeatingOn { get; private set; }
    public bool IsTemperatureCritical { get; private set; }
    public bool IsSoilDry { get; private set; }
    public Season OperatingSeason { get; private set; } = Season.Spring;
    public bool IsVentilated => VentOpen || DoorOpen;
    public bool IrrigationWorking => DripIrrigation.IsWorking;

    public virtual void ConfigureForSeason(Season season)
    {
        OperatingSeason = season;
    }

    public virtual void ControlClimate(EnvironmentSnapshot outside)
    {
    }

    public void OpenVent()
    {
        if (VentOpen) return;
        VentOpen = true;
        RaiseEquipmentChanged(EquipmentKind.Vent, true, "Форточки открыты");
    }

    public void CloseVent()
    {
        if (!VentOpen) return;
        VentOpen = false;
        RaiseEquipmentChanged(EquipmentKind.Vent, false, "Форточки закрыты");
    }

    public void OpenDoor()
    {
        if (DoorOpen) return;
        DoorOpen = true;
        RaiseEquipmentChanged(EquipmentKind.Door, true, "Дверь открыта");
    }

    public void CloseDoor()
    {
        if (!DoorOpen) return;
        DoorOpen = false;
        RaiseEquipmentChanged(EquipmentKind.Door, false, "Дверь закрыта");
    }

    public void TurnLightOn()
    {
        if (LightOn) return;
        LightOn = true;
        RaiseEquipmentChanged(EquipmentKind.Light, true, "Искусственное освещение включено");
    }

    public void TurnLightOff()
    {
        if (!LightOn) return;
        LightOn = false;
        RaiseEquipmentChanged(EquipmentKind.Light, false, "Искусственное освещение выключено");
    }

    public void TurnHeatingOn()
    {
        if (HeatingOn) return;
        HeatingOn = true;
        RaiseEquipmentChanged(EquipmentKind.Heating, true, "Обогреватель включён");
    }

    public void TurnHeatingOff()
    {
        if (!HeatingOn) return;
        HeatingOn = false;
        RaiseEquipmentChanged(EquipmentKind.Heating, false, "Обогреватель выключен");
    }

    public void StartIrrigation() => DripIrrigation.TurnOn();

    public void StopIrrigation() => DripIrrigation.TurnOff();

    public void RunIrrigation(double elapsedHours)
    {
        double supplied = DripIrrigation.Supply(elapsedHours);
        if (supplied <= 0) return;

        WaterSoil(supplied);
        if (SoilMoisture >= OverwateringThreshold)
            DripIrrigation.TurnOff();
    }

    public void WaterSoil(double amount)
    {
        if (amount <= 0) return;
        SetSoilMoisture(SoilMoisture + amount);
    }

    public void SetInsideTemperature(double value)
    {
        InsideTemperature = value;

        bool critical = value < CriticalColdTemperature || value > CriticalHotTemperature;
        if (critical && !IsTemperatureCritical)
        {
            CriticalTemperatureReached?.Invoke(this,
                new CriticalTemperatureEventArgs(Name, value, value > CriticalHotTemperature));
        }
        IsTemperatureCritical = critical;
    }

    public void SetAirHumidity(double value) => AirHumidity = Math.Clamp(value, 20.0, 100.0);

    public void SetSoilMoisture(double value)
    {
        SoilMoisture = Math.Clamp(value, 0.0, 100.0);

        if (!IsSoilDry && SoilMoisture < DrySoilThreshold)
        {
            IsSoilDry = true;
            SoilTooDry?.Invoke(this, new SoilMoistureAlertEventArgs(Name, SoilMoisture));
        }
        else if (IsSoilDry && SoilMoisture >= DrySoilRecoveryThreshold)
        {
            IsSoilDry = false;
        }
    }

    private void RaiseEquipmentChanged(EquipmentKind kind, bool isOn, string message) =>
        EquipmentChanged?.Invoke(this, new EquipmentChangedEventArgs(Name, kind, isOn, message));
}
