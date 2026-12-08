namespace SmartGreenhouse;

public enum Season
{
    Spring,
    Summer,
    Autumn,
    Winter
}

public enum WeatherType
{
    Sunny,
    Rain,
    Snow
}

public enum DayPart
{
    Night,
    Morning,
    Day,
    Evening
}

/// <summary>Виды внутреннего оборудования теплицы, о смене состояния которого сообщает событие.</summary>
public enum EquipmentKind
{
    Vent,
    Door,
    Light,
    Heating
}

/// <summary>Вид визита работника: утреннее обслуживание или вечернее закрытие.</summary>
public enum VisitKind
{
    Morning,
    Evening
}

/// <summary>Этапы видимой работы человека у обычной теплицы.</summary>
public enum WorkerPhase
{
    Offscreen,
    MorningWalkingToDoor,
    MorningWalkingToHeater,
    MorningPressingHeaterButton,
    MorningWalkingToVentButton,
    MorningPressingVentButton,
    MorningWalkingToWateringArea,
    MorningWatering,
    MorningLeaving,
    EveningWalkingToVentButton,
    EveningPressingVentButton,
    EveningWalkingToHeater,
    EveningPressingHeaterButton,
    EveningWalkingToDoor,
    EveningClosingDoor,
    EveningLeaving
}
