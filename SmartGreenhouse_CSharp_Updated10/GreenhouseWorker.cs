namespace SmartGreenhouse;

/// <summary>
/// Работник обычной теплицы — внешний по отношению к теплице объект со своим состоянием.
/// Каждое утро в 06:00 он приходит с края экрана, выполняет работы последовательно и уходит.
/// В 20:00 приходит повторно: закрывает форточки и дверь, выключает освещение, полив и обогреватель.
/// Начало визитов запускают события внешней среды (MorningStarted / EveningStarted).
/// </summary>
public sealed class GreenhouseWorker
{
    private const int ExitX = 790;
    private const int DoorX = 430;
    private const int HeaterX = 615;
    private const int VentButtonX = 640;
    private const int WateringX = 520;

    private readonly Greenhouse _greenhouse;
    private int _lastMorningDay = -1;
    private int _lastEveningDay = -1;
    private int _currentDay;
    private double _phaseMinutesRemaining;
    private WorkerPhase _phase = WorkerPhase.Offscreen;
    private VisitKind _currentVisit = VisitKind.Morning;
    private int _positionX = ExitX;
    private bool _wateringRequested;
    private EnvironmentSimulator? _environment;


    public GreenhouseWorker(Greenhouse greenhouse, EnvironmentSimulator environment)
    {
        _greenhouse = greenhouse;
        _environment = environment;
        _environment.MorningStarted += new DayPartStartedHandler(OnMorningStarted);
        _environment.EveningStarted += new DayPartStartedHandler(OnEveningStarted);
    }

    // ---------- События (объявлены явно, простые события без контейнера) ----------

    public event WorkerVisitStartedHandler? VisitStarted;

    public event WorkerActionHandler? ActionPerformed;

    public event WorkerVisitCompletedHandler? VisitCompleted;

    // ---------- Свойства ----------

    public WorkerPhase Phase => _phase;
    public VisitKind CurrentVisit => _currentVisit;
    public bool IsAtWork => _phase != WorkerPhase.Offscreen;
    public bool IsVisible => IsAtWork;
    public int PositionX => _positionX;

    /// <summary>Датчик сообщил о пересыхании почвы: полив будет выполнен при ближайшем визите.</summary>
    public bool IsWateringRequested => _wateringRequested;

    public bool IsWalking => _phase is WorkerPhase.MorningWalkingToDoor
        or WorkerPhase.MorningWalkingToHeater
        or WorkerPhase.MorningWalkingToVentButton
        or WorkerPhase.MorningWalkingToWateringArea
        or WorkerPhase.MorningLeaving
        or WorkerPhase.EveningWalkingToVentButton
        or WorkerPhase.EveningWalkingToHeater
        or WorkerPhase.EveningWalkingToDoor
        or WorkerPhase.EveningLeaving;

    public bool IsPressingHeaterButton => _phase is WorkerPhase.MorningPressingHeaterButton
        or WorkerPhase.EveningPressingHeaterButton;

    public bool IsPressingVentButton => _phase is WorkerPhase.MorningPressingVentButton
        or WorkerPhase.EveningPressingVentButton;

    public bool IsWatering => _phase == WorkerPhase.MorningWatering;

    public string ActivityText => _phase switch
    {
        WorkerPhase.MorningWalkingToDoor => "идёт к двери теплицы",
        WorkerPhase.MorningWalkingToHeater => "подходит к обогревателю",
        WorkerPhase.MorningPressingHeaterButton => "нажимает кнопку обогревателя",
        WorkerPhase.MorningWalkingToVentButton => "идёт к кнопке форточек",
        WorkerPhase.MorningPressingVentButton => "нажимает кнопку открытия форточек",
        WorkerPhase.MorningWalkingToWateringArea => "идёт к системе полива",
        WorkerPhase.MorningWatering => "поливает растения",
        WorkerPhase.MorningLeaving => "уходит после утренней работы",
        WorkerPhase.EveningWalkingToVentButton => "подходит закрыть форточки",
        WorkerPhase.EveningPressingVentButton => "нажимает кнопку закрытия форточек",
        WorkerPhase.EveningWalkingToHeater => "подходит к обогревателю",
        WorkerPhase.EveningPressingHeaterButton => "нажимает кнопку выключения оборудования",
        WorkerPhase.EveningWalkingToDoor => "идёт закрывать дверь",
        WorkerPhase.EveningClosingDoor => "закрывает дверь",
        WorkerPhase.EveningLeaving => "уходит после вечернего обслуживания",
        _ => "вне теплицы"
    };

    // ---------- Подписки на события других классов ----------

    /// <summary>
    /// Подписка работника на события внешней среды: в 06:00 он начинает утренний визит,
    /// в 20:00 – вечерний.
    /// </summary>
    public void ListenToEnvironment(EnvironmentSimulator environment)
    {
        StopListeningToEnvironment();
        _environment = environment;
        _environment.MorningStarted += new DayPartStartedHandler(OnMorningStarted);
        _environment.EveningStarted += new DayPartStartedHandler(OnEveningStarted);
    }

    /// <summary>Подписка работника на сигнал датчика влажности обслуживаемой теплицы.</summary>
    public void ListenToGreenhouse()
    {
        _greenhouse.SoilTooDry += new SoilMoistureAlertHandler(OnSoilTooDry);
    }

    /// <summary>Отписка от всех событий (оператор -=).</summary>
    public void StopListening()
    {
        StopListeningToEnvironment();
        _greenhouse.SoilTooDry -= new SoilMoistureAlertHandler(OnSoilTooDry);
    }

    private void StopListeningToEnvironment()
    {
        if (_environment == null) return;
        _environment.MorningStarted -= new DayPartStartedHandler(OnMorningStarted);
        _environment.EveningStarted -= new DayPartStartedHandler(OnEveningStarted);
        _environment = null;
    }

    // ---------- Обработчики событий ----------

    /// <summary>Наступило утро – работник идёт на утренний визит.</summary>
    private void OnMorningStarted(object? sender, DayPartEventArgs e) =>
        StartVisit(VisitKind.Morning, e.DayNumber);

    /// <summary>Наступил вечер – работник идёт закрывать теплицу.</summary>
    private void OnEveningStarted(object? sender, DayPartEventArgs e) =>
        StartVisit(VisitKind.Evening, e.DayNumber);

    /// <summary>Почва пересохла – работник запоминает, что её нужно полить.</summary>
    private void OnSoilTooDry(object? sender, SoilMoistureAlertEventArgs e)
    {
        _wateringRequested = true;
        RaiseAction("Работник получил сигнал датчика: почва пересохла, полив будет выполнен при ближайшем визите");
    }

    // ---------- Методы ----------

    private void StartVisit(VisitKind kind, int dayNumber)
    {
        if (IsAtWork) return;

        if (kind == VisitKind.Morning)
        {
            if (_lastMorningDay == dayNumber) return;
            _lastMorningDay = dayNumber;
        }
        else
        {
            if (_lastEveningDay == dayNumber) return;
            _lastEveningDay = dayNumber;
        }

        _currentVisit = kind;
        _currentDay = dayNumber;
        _positionX = ExitX; // Визит всегда начинается за правым краем сцены.
        SetPhase(kind == VisitKind.Morning
            ? WorkerPhase.MorningWalkingToDoor
            : WorkerPhase.EveningWalkingToVentButton);
        VisitStarted?.Invoke(this, new WorkerVisitEventArgs(kind, dayNumber));
    }

    public void Advance(double elapsedMinutes)
    {
        if (!IsAtWork || elapsedMinutes <= 0) return;

        switch (_phase)
        {
            case WorkerPhase.MorningWalkingToDoor:
                if (MoveTowards(DoorX, elapsedMinutes))
                {
                    _greenhouse.OpenDoor();
                    _greenhouse.TurnLightOn();
                    RaiseAction("Работник подошёл к теплице, открыл дверь и включил внутреннее освещение");
                    SetPhase(WorkerPhase.MorningWalkingToHeater);
                }
                break;

            case WorkerPhase.MorningWalkingToHeater:
                if (MoveTowards(HeaterX, elapsedMinutes))
                {
                    _greenhouse.TurnHeatingOn();
                    RaiseAction("Работник подошёл к обогревателю и нажал кнопку включения");
                    SetPhase(WorkerPhase.MorningPressingHeaterButton, 4.0);
                }
                break;

            case WorkerPhase.MorningPressingHeaterButton:
                if (Wait(elapsedMinutes)) SetPhase(WorkerPhase.MorningWalkingToVentButton);
                break;

            case WorkerPhase.MorningWalkingToVentButton:
                if (MoveTowards(VentButtonX, elapsedMinutes))
                {
                    _greenhouse.OpenVent();
                    RaiseAction("Работник нажал кнопку на панели — форточки открылись");
                    SetPhase(WorkerPhase.MorningPressingVentButton, 4.0);
                }
                break;

            case WorkerPhase.MorningPressingVentButton:
                if (Wait(elapsedMinutes)) SetPhase(WorkerPhase.MorningWalkingToWateringArea);
                break;

            case WorkerPhase.MorningWalkingToWateringArea:
                if (MoveTowards(WateringX, elapsedMinutes))
                {
                    _greenhouse.StartIrrigation();
                    _greenhouse.WaterSoil(20.0);
                    _wateringRequested = false;
                    RaiseAction($"Работник включил капельный полив и полил растения (влажность почвы {_greenhouse.SoilMoisture:F0}%)");
                    SetPhase(WorkerPhase.MorningWatering, 12.0);
                }
                break;

            case WorkerPhase.MorningWatering:
                if (Wait(elapsedMinutes))
                {
                    _greenhouse.StopIrrigation();
                    RaiseAction("Полив завершён; работник направляется к выходу");
                    SetPhase(WorkerPhase.MorningLeaving);
                }
                break;

            case WorkerPhase.MorningLeaving:
                if (MoveTowards(ExitX, elapsedMinutes)) FinishVisit();
                break;

            case WorkerPhase.EveningWalkingToVentButton:
                if (MoveTowards(VentButtonX, elapsedMinutes))
                {
                    _greenhouse.CloseVent();
                    RaiseAction("Работник нажал кнопку закрытия форточек");
                    SetPhase(WorkerPhase.EveningPressingVentButton, 4.0);
                }
                break;

            case WorkerPhase.EveningPressingVentButton:
                if (Wait(elapsedMinutes)) SetPhase(WorkerPhase.EveningWalkingToHeater);
                break;

            case WorkerPhase.EveningWalkingToHeater:
                if (MoveTowards(HeaterX, elapsedMinutes))
                {
                    _greenhouse.TurnHeatingOff();
                    _greenhouse.TurnLightOff();
                    _greenhouse.StopIrrigation();
                    RaiseAction("Работник подошёл к обогревателю и нажал кнопку выключения отопления, освещения и полива");
                    if (_wateringRequested)
                    {
                        _greenhouse.WaterSoil(25.0);
                        _wateringRequested = false;
                        RaiseAction($"Работник по сигналу датчика полил почву вручную (влажность почвы {_greenhouse.SoilMoisture:F0}%)");
                    }
                    SetPhase(WorkerPhase.EveningPressingHeaterButton, 4.0);
                }
                break;

            case WorkerPhase.EveningPressingHeaterButton:
                if (Wait(elapsedMinutes)) SetPhase(WorkerPhase.EveningWalkingToDoor);
                break;

            case WorkerPhase.EveningWalkingToDoor:
                if (MoveTowards(DoorX, elapsedMinutes))
                {
                    _greenhouse.CloseDoor();
                    RaiseAction("Работник закрыл дверь теплицы");
                    SetPhase(WorkerPhase.EveningClosingDoor, 4.0);
                }
                break;

            case WorkerPhase.EveningClosingDoor:
                if (Wait(elapsedMinutes)) SetPhase(WorkerPhase.EveningLeaving);
                break;

            case WorkerPhase.EveningLeaving:
                if (MoveTowards(ExitX, elapsedMinutes)) FinishVisit();
                break;
        }
    }

    private void FinishVisit()
    {
        SetPhase(WorkerPhase.Offscreen);
        VisitCompleted?.Invoke(this, new WorkerVisitEventArgs(_currentVisit, _currentDay));
    }

    private void RaiseAction(string message) =>
        ActionPerformed?.Invoke(this, new WorkerActionEventArgs(_phase, message));

    private bool MoveTowards(int targetX, double elapsedMinutes)
    {
        double step = Math.Max(1.0, elapsedMinutes * 8.0);
        if (_positionX < targetX) _positionX = (int)Math.Min(targetX, _positionX + step);
        else if (_positionX > targetX) _positionX = (int)Math.Max(targetX, _positionX - step);
        return _positionX == targetX;
    }

    private bool Wait(double elapsedMinutes)
    {
        _phaseMinutesRemaining -= elapsedMinutes;
        return _phaseMinutesRemaining <= 0;
    }

    private void SetPhase(WorkerPhase phase, double waitMinutes = 0)
    {
        _phase = phase;
        _phaseMinutesRemaining = waitMinutes;
    }
}
