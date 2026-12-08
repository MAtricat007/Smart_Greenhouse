using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SmartGreenhouse;

/// <summary>
/// Главная форма: создаёт объекты модели, подключает классы-подписчики (работник, умная теплица,
/// визуальные модели, аварийная защита подписываются на события сами – методами ListenTo)
/// и подписывает собственные обработчики, которые пишут в журнал и обновляют интерфейс. Статические элементы окна (рамки, подписи, ползунки, журнал,
/// панели сцен, таймеры) описаны в MainForm.Designer.cs и редактируются в конструкторе
/// форм Visual Studio. Отрисовка динамической сцены вынесена в MainForm.Drawing.cs.
/// </summary>
public sealed partial class MainForm : Form
{
    private readonly Season _season;
    private readonly EnvironmentSimulator _environment;
    private readonly GreenhouseClimateModel _climateModel = new();
    private readonly SmartGreenhouse _smartGreenhouse = new("Умная теплица");
    private readonly Greenhouse _ordinaryGreenhouse = new("Обычная теплица");
    private readonly GreenhouseWorker _worker;
    private readonly GreenhouseVisual _smartVisual = new();
    private readonly GreenhouseVisual _ordinaryVisual = new();
    private readonly EmergencyProtection _emergency = new();

    private Bitmap _sunSprite = null!;
    private Bitmap _moonSprite = null!;
    private Bitmap _ventClosedSprite = null!;
    private Bitmap _ventOpenSprite = null!;
    private Bitmap _doorClosedSprite = null!;
    private Bitmap _doorOpenSprite = null!;
    private Bitmap _lampOffSprite = null!;
    private Bitmap _lampOnSprite = null!;
    private Bitmap _heaterOffSprite = null!;
    private Bitmap _heaterOnSprite = null!;
    private Bitmap _plantSprite = null!;
    private Bitmap _irrigationSprite = null!;
    private bool _syncingTimeTrack;
    private int _animationFrame;

    public MainForm(Season season)
    {
        InitializeComponent(); // Статические элементы окна — см. MainForm.Designer.cs.

        _season = season;
        _environment = new EnvironmentSimulator(season);
        _worker = new GreenhouseWorker(_ordinaryGreenhouse, _environment);

        CreatePlantModels();
        SubscribeToEvents();
        LoadSprites();
        UpdateStatus();

        _ordinaryGreenhouse.ConfigureForSeason(season);
        _smartGreenhouse.ConfigureForSeason(season);

        Log($"Симуляция запущена. Выбран сезон: {DisplayNames.SeasonText(season)}");
        Log(SeasonDescription(season));
        LogWeatherImpact(_environment.Current.Weather);
        Log($"Умная теплица: {_smartGreenhouse.Describe()}");
        Log("Обычная теплица: работник обслуживает её в 06:00 и закрывает/выключает в 20:00.");

        _smartGreenhouse.ControlClimate(_environment.Current);
        UpdateStatus();
        simulationTimer.Start();
        animationTimer.Start();
    }

    /// <summary>Сезон, выбранный для текущей симуляции.</summary>
    public Season SelectedSeason => _season;

    private static string SeasonDescription(Season season) => season switch
    {
        Season.Spring or Season.Autumn => "Условия сезона: днём +10 °C, ночью 0 °C; дожди вероятны часто.",
        Season.Summer => "Условия сезона: днём +30 °C, ночью +15 °C; дождь бывает редко.",
        _ => "Условия сезона: днём −10 °C, ночью −15 °C; дождей нет, снегопад снижает температуру ещё на 5 °C."
    };

    private void CreatePlantModels()
    {
        for (int i = 0; i < _smartGreenhouse.PlantCount; i++)
        {
            int x = 120 + (i % 4) * 95;
            int y = 365 + (i / 4) * 38;
            _smartVisual.Plants.Add(new PlantModel("Растение", x, y));
            _ordinaryVisual.Plants.Add(new PlantModel("Растение", x, y));
        }
    }

    // =====================================================================
    //  Явные подписки на события модели
    //  Формат: источник.Событие += new ТипДелегата(метод-обработчик);
    //  События элементов управления (ползунки, таймеры, Paint, FormClosed)
    //  подписаны так же явно, но в MainForm.Designer.cs.
    // =====================================================================

    private void SubscribeToEvents()
    {
        SubscribeToEnvironmentEvents();
        SubscribeToGreenhouseEvents();
        SubscribeToWorkerEvents();
        ConnectModelSubscribers();
    }

    /// <summary>
    /// Подключение классов-подписчиков модели: каждый из них сам выполняет подписку (оператор +=)
    /// внутри своего метода ListenTo и сам реагирует на события.
    /// </summary>
    private void ConnectModelSubscribers()
    {
        _worker.ListenToGreenhouse();
        _smartGreenhouse.ListenTo(_environment);
        _smartVisual.ListenTo(_smartGreenhouse);
        _ordinaryVisual.ListenTo(_ordinaryGreenhouse);
        _emergency.ListenTo(_smartGreenhouse);
    }

    /// <summary>Отписка всех классов-подписчиков при закрытии окна.</summary>
    private void DisconnectModelSubscribers()
    {
        _emergency.StopListening();
        _ordinaryVisual.StopListening();
        _smartVisual.StopListening();
        _smartGreenhouse.StopListening();
        _worker.StopListening();
    }

    private void SubscribeToEnvironmentEvents()
    {
        _environment.WeatherChanged += new WeatherChangedHandler(OnWeatherChanged);

        // Форма пишет в журнал «наступило утро/вечер»; работник подписывается на эти же события
        // сам (GreenhouseWorker.ListenToEnvironment) и начинает визит.
        _environment.MorningStarted += new DayPartStartedHandler(OnMorningStarted);
        _environment.EveningStarted += new DayPartStartedHandler(OnEveningStarted);
    }

    private void SubscribeToGreenhouseEvents()
    {
        _smartGreenhouse.EquipmentChanged += new EquipmentChangedHandler(OnEquipmentChanged);
        _smartGreenhouse.CriticalTemperatureReached += new CriticalTemperatureHandler(OnCriticalTemperature);
        _smartGreenhouse.SoilTooDry += new SoilMoistureAlertHandler(OnSoilTooDry);
        _smartGreenhouse.DripIrrigation.StateChanged += new IrrigationStateChangedHandler(OnSmartIrrigationStateChanged);
        _smartGreenhouse.AutomationDecisionMade += new AutomationDecisionHandler(OnAutomationDecision);

        _ordinaryGreenhouse.EquipmentChanged += new EquipmentChangedHandler(OnEquipmentChanged);
        _ordinaryGreenhouse.CriticalTemperatureReached += new CriticalTemperatureHandler(OnCriticalTemperature);
        _ordinaryGreenhouse.SoilTooDry += new SoilMoistureAlertHandler(OnSoilTooDry);
        _ordinaryGreenhouse.DripIrrigation.StateChanged += new IrrigationStateChangedHandler(OnOrdinaryIrrigationStateChanged);
    }

    private void SubscribeToWorkerEvents()
    {
        _worker.VisitStarted += new WorkerVisitStartedHandler(OnWorkerVisitStarted);
        _worker.ActionPerformed += new WorkerActionHandler(OnWorkerAction);
        _worker.VisitCompleted += new WorkerVisitCompletedHandler(OnWorkerVisitCompleted);
    }

    // =====================================================================
    //  Спрайты
    // =====================================================================

    private void LoadSprites()
    {
        _sunSprite = LoadSprite("sun.png");
        _moonSprite = LoadSprite("moon.png");
        _ventClosedSprite = LoadSprite("vent_closed.png");
        _ventOpenSprite = LoadSprite("vent_open.png");
        _doorClosedSprite = LoadSprite("door_closed.png");
        _doorOpenSprite = LoadSprite("door_open.png");
        _lampOffSprite = LoadSprite("lamp_off.png");
        _lampOnSprite = LoadSprite("lamp_on.png");
        _heaterOffSprite = LoadSprite("heater_off.png");
        _heaterOnSprite = LoadSprite("heater_on.png");
        _plantSprite = LoadSprite("plant.png");
        _irrigationSprite = LoadSprite("drip_irrigation.png");
    }

    private static Bitmap LoadSprite(string fileName)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Assets", fileName);
        if (File.Exists(path))
        {
            using var source = new Bitmap(path);
            return new Bitmap(source);
        }

        var fallback = new Bitmap(64, 64);
        using Graphics g = Graphics.FromImage(fallback);
        g.Clear(Color.Transparent);
        g.SmoothingMode = SmoothingMode.None;
        using var pen = new Pen(Color.FromArgb(35, 48, 58), 4);
        using var brush = new SolidBrush(fileName.Contains("on", StringComparison.OrdinalIgnoreCase)
            ? Color.Gold : Color.LightSteelBlue);
        g.FillRectangle(brush, 12, 12, 40, 40);
        g.DrawRectangle(pen, 12, 12, 40, 40);
        return fallback;
    }

    // =====================================================================
    //  Журнал и обработчики событий модели
    // =====================================================================

    private void Log(string message)
    {
        if (logBox is null || logBox.IsDisposed) return;
        logBox.AppendText($"{_environment.TimeText} [день {_environment.DayNumber}]  {message}{Environment.NewLine}");
    }

    private void OnWeatherChanged(object? sender, WeatherChangedEventArgs e)
    {
        Log(e.ToLogText());
        LogWeatherImpact(e.NewWeather);
        UpdateStatus();
        InvalidateScenes();
    }

    private void OnMorningStarted(object? sender, DayPartEventArgs e)
    {
        Log(e.ToLogText());
        UpdateStatus();
        ordinaryScene.Invalidate();
    }

    private void OnEveningStarted(object? sender, DayPartEventArgs e)
    {
        Log(e.ToLogText());
        UpdateStatus();
        ordinaryScene.Invalidate();
    }

    private void LogWeatherImpact(WeatherType weather)
    {
        string impact = weather switch
        {
            WeatherType.Rain => "Влияние дождя: наружная влажность высокая, почва в теплицах высыхает медленнее, солнечный нагрев слабее.",
            WeatherType.Snow => "Влияние снегопада: наружная температура снижена на 5 °C; дождь зимой не моделируется.",
            _ => "Влияние солнца: теплица получает дополнительный нагрев, а влажность почвы уменьшается быстрее."
        };
        Log(impact);
    }

    private void OnEquipmentChanged(object? sender, EquipmentChangedEventArgs e)
    {
        Log(e.ToLogText());
        UpdateStatus();
        InvalidateScenes();
    }

    private void OnCriticalTemperature(object? sender, CriticalTemperatureEventArgs e)
    {
        Log(e.ToLogText());
    }

    private void OnSoilTooDry(object? sender, SoilMoistureAlertEventArgs e)
    {
        Log(e.ToLogText());
    }

    private void OnSmartIrrigationStateChanged(object? sender, IrrigationStateEventArgs e)
    {
        Log(e.ToLogText());
        UpdateStatus();
        smartScene.Invalidate();
    }

    private void OnOrdinaryIrrigationStateChanged(object? sender, IrrigationStateEventArgs e)
    {
        Log(e.ToLogText());
        UpdateStatus();
        ordinaryScene.Invalidate();
    }

    private void OnAutomationDecision(object? sender, AutomationDecisionEventArgs e)
    {
        lblSmartDecision.Text = e.ToStatusText(_environment.TimeText);
    }

    private void OnWorkerVisitStarted(object? sender, WorkerVisitEventArgs e)
    {
        Log(e.ToStartText());
        UpdateStatus();
        ordinaryScene.Invalidate();
    }

    private void OnWorkerAction(object? sender, WorkerActionEventArgs e)
    {
        Log(e.ToLogText());
        UpdateStatus();
        ordinaryScene.Invalidate();
    }

    private void OnWorkerVisitCompleted(object? sender, WorkerVisitEventArgs e)
    {
        Log(e.ToFinishText());
        UpdateStatus();
        ordinaryScene.Invalidate();
    }

    // =====================================================================
    //  Обновление интерфейса
    // =====================================================================

    private static string IrrigationText(Greenhouse greenhouse) =>
        greenhouse.IrrigationWorking ? "РАБОТАЕТ" : "НЕ РАБОТАЕТ";

    private void UpdateStatus()
    {
        EnvironmentSnapshot environment = _environment.Current;
        string outside = environment.FormatOutsideTemperature();

        lblSeason.Text = $"Сезон: {DisplayNames.SeasonText(environment.Season)}";
        lblDay.Text = $"День: {environment.DayNumber}";
        lblTime.Text = $"Время: {_environment.TimeText}";
        lblPart.Text = $"Период: {DisplayNames.DayPartText(environment.DayPart)}";
        lblWeather.Text = $"Погода: {DisplayNames.WeatherText(environment.Weather)}";
        lblOutsideTemp.Text = $"Снаружи: {outside}";

        lblSmartInside.Text = $"Внутри: {_smartGreenhouse.InsideTemperature:F1} °C";
        lblSmartOutside.Text = $"Снаружи: {outside}";
        lblSmartHumidity.Text = $"Влажность воздуха: {_smartGreenhouse.AirHumidity:F0}%";
        lblSmartSoil.Text = $"Влажность почвы: {_smartGreenhouse.SoilMoisture:F0}%";
        lblSmartVent.Text = $"Форточки: {(_smartGreenhouse.VentOpen ? "открыты" : "закрыты")}";
        lblSmartDoor.Text = $"Дверь: {(_smartGreenhouse.DoorOpen ? "открыта" : "закрыта")}";
        lblSmartEquipment.Text =
            $"Свет: {DisplayNames.OnOffText(_smartGreenhouse.LightOn)} | Обогреватель: {DisplayNames.OnOffText(_smartGreenhouse.HeatingOn)} | Капельный полив: {IrrigationText(_smartGreenhouse)}";
        lblSmartAutomation.Text =
            $"Автоматика активна | целевая температура: {_smartGreenhouse.TargetTemperature:F0} °C | капельный полив: {IrrigationText(_smartGreenhouse)}";

        lblOrdinaryInside.Text = $"Внутри: {_ordinaryGreenhouse.InsideTemperature:F1} °C";
        lblOrdinaryOutside.Text = $"Снаружи: {outside}";
        lblOrdinaryHumidity.Text = $"Влажность воздуха: {_ordinaryGreenhouse.AirHumidity:F0}%";
        lblOrdinarySoil.Text = $"Влажность почвы: {_ordinaryGreenhouse.SoilMoisture:F0}%";
        lblOrdinaryVent.Text = $"Форточки: {(_ordinaryGreenhouse.VentOpen ? "открыты" : "закрыты")}";
        lblOrdinaryDoor.Text = $"Дверь: {(_ordinaryGreenhouse.DoorOpen ? "открыта" : "закрыта")}";
        lblOrdinaryEquipment.Text =
            $"Свет: {DisplayNames.OnOffText(_ordinaryGreenhouse.LightOn)} | Обогреватель: {DisplayNames.OnOffText(_ordinaryGreenhouse.HeatingOn)} | Капельный полив: {IrrigationText(_ordinaryGreenhouse)}";

        lblWorkerState.Text = _worker.IsAtWork
            ? $"Работник: {_worker.ActivityText}"
            : "Работник: вне кадра; следующее обслуживание по расписанию";
        lblWorkerSchedule.Text = "График: утренний визит 06:00 · закрытие и отключение 20:00";
        lblSpeedValue.Text = $"×{speedTrack.Value}";

        int timeTrackValue = Math.Clamp((int)Math.Round(_environment.MinutesOfDay / 15.0), 0, 95);
        if (timeTrack.Value != timeTrackValue)
        {
            _syncingTimeTrack = true;
            timeTrack.Value = timeTrackValue;
            _syncingTimeTrack = false;
        }
    }

    private void InvalidateScenes()
    {
        smartScene.Invalidate();
        ordinaryScene.Invalidate();
    }

    // =====================================================================
    //  Обработчики событий элементов управления (подписки — в MainForm.Designer.cs)
    // =====================================================================

    private void TimeTrack_ValueChanged(object? sender, EventArgs e)
    {
        if (_syncingTimeTrack) return;
        _environment.SetTimeOfDay(timeTrack.Value * 15);
        _smartGreenhouse.ControlClimate(_environment.Current);
        UpdateStatus();
        InvalidateScenes();
    }

    private void SpeedTrack_ValueChanged(object? sender, EventArgs e)
    {
        lblSpeedValue.Text = $"×{speedTrack.Value}";
    }

    private void SimulationTimer_Tick(object? sender, EventArgs e)
    {
        double deltaMinutes = 0.5 * speedTrack.Value;
        double elapsedHours = deltaMinutes / 60.0;

        // 1. Внешний мир: время, погода (события утра/вечера запускают работника).
        _environment.Advance(deltaMinutes);
        EnvironmentSnapshot environment = _environment.Current;

        // 2. Внешнее воздействие на показатели теплиц.
        _climateModel.Update(_smartGreenhouse, environment, elapsedHours);
        _climateModel.Update(_ordinaryGreenhouse, environment, elapsedHours);

        // 3. Внутреннее управление: самоуправление теплиц (умная — автоматика, обычная — ничего) и капельный полив.
        _smartGreenhouse.ControlClimate(environment);
        _ordinaryGreenhouse.ControlClimate(environment);
        _smartGreenhouse.RunIrrigation(elapsedHours);
        _ordinaryGreenhouse.RunIrrigation(elapsedHours);

        // 4. Работник действует независимо от теплиц.
        _worker.Advance(deltaMinutes);

        _smartVisual.GrowPlants();
        _ordinaryVisual.GrowPlants();

        UpdateStatus();
        InvalidateScenes();
    }

    private void AnimationTimer_Tick(object? sender, EventArgs e)
    {
        _animationFrame++;
        double step = 0.07 + speedTrack.Value * 0.002;
        _smartVisual.Door.AnimateStep(step);
        _ordinaryVisual.Door.AnimateStep(step);
        _smartVisual.AnimateVent(step);
        _ordinaryVisual.AnimateVent(step);
        InvalidateScenes();
    }

    private void SmartScene_Paint(object? sender, PaintEventArgs e) =>
        PaintScene(sender, e, _smartGreenhouse, _smartVisual, true);

    private void OrdinaryScene_Paint(object? sender, PaintEventArgs e) =>
        PaintScene(sender, e, _ordinaryGreenhouse, _ordinaryVisual, false);

    private void MainForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        DisconnectModelSubscribers();
        simulationTimer.Stop();
        animationTimer.Stop();
        _sunSprite?.Dispose();
        _moonSprite?.Dispose();
        _ventClosedSprite?.Dispose();
        _ventOpenSprite?.Dispose();
        _doorClosedSprite?.Dispose();
        _doorOpenSprite?.Dispose();
        _lampOffSprite?.Dispose();
        _lampOnSprite?.Dispose();
        _heaterOffSprite?.Dispose();
        _heaterOnSprite?.Dispose();
        _plantSprite?.Dispose();
        _irrigationSprite?.Dispose();
    }
}
