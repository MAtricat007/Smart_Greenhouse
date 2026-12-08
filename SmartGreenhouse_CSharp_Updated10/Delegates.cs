namespace SmartGreenhouse;

// Все делегаты проекта объявлены явно. Каждый из них используется в объявлении события
// и имеет хотя бы одного подписчика (см. MainForm.SubscribeToEvents и документ с тройками).

// --- Внешняя среда ---
public delegate void WeatherChangedHandler(object? sender, WeatherChangedEventArgs e);
public delegate void DayPartStartedHandler(object? sender, DayPartEventArgs e);

// --- Внутреннее состояние теплицы ---
public delegate void EquipmentChangedHandler(object? sender, EquipmentChangedEventArgs e);
public delegate void CriticalTemperatureHandler(object? sender, CriticalTemperatureEventArgs e);
public delegate void SoilMoistureAlertHandler(object? sender, SoilMoistureAlertEventArgs e);
public delegate void IrrigationStateChangedHandler(object? sender, IrrigationStateEventArgs e);

// --- Умная теплица ---
public delegate void AutomationDecisionHandler(object? sender, AutomationDecisionEventArgs e);

// --- Работник ---
public delegate void WorkerVisitStartedHandler(object? sender, WorkerVisitEventArgs e);
public delegate void WorkerActionHandler(object? sender, WorkerActionEventArgs e);
public delegate void WorkerVisitCompletedHandler(object? sender, WorkerVisitEventArgs e);
