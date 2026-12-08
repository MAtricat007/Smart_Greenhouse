#nullable disable
namespace SmartGreenhouse;

partial class MainForm
{
    /// <summary>Контейнер компонентов (таймеры).</summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>Освобождение ресурсов, используемых формой.</summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Код, автоматически созданный конструктором форм Windows

    /// <summary>
    /// Метод для поддержки конструктора — не изменяйте его содержимое в редакторе кода.
    /// Здесь описаны только статические элементы окна (рамки, подписи, ползунки, журнал);
    /// всё, что меняется во время работы, обновляется из MainForm.cs и MainForm.Drawing.cs.
    /// </summary>
    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.environmentGroup = new System.Windows.Forms.GroupBox();
        this.lblSeason = new System.Windows.Forms.Label();
        this.lblDay = new System.Windows.Forms.Label();
        this.lblTime = new System.Windows.Forms.Label();
        this.lblPart = new System.Windows.Forms.Label();
        this.lblWeather = new System.Windows.Forms.Label();
        this.lblOutsideTemp = new System.Windows.Forms.Label();
        this.timeCaption = new System.Windows.Forms.Label();
        this.timeTrack = new System.Windows.Forms.TrackBar();
        this.speedCaption = new System.Windows.Forms.Label();
        this.speedTrack = new System.Windows.Forms.TrackBar();
        this.lblSpeedValue = new System.Windows.Forms.Label();
        this.smartGroup = new System.Windows.Forms.GroupBox();
        this.smartScene = new DoubleBufferedPanel();
        this.lblSmartInside = new System.Windows.Forms.Label();
        this.lblSmartOutside = new System.Windows.Forms.Label();
        this.lblSmartHumidity = new System.Windows.Forms.Label();
        this.lblSmartSoil = new System.Windows.Forms.Label();
        this.lblSmartVent = new System.Windows.Forms.Label();
        this.lblSmartDoor = new System.Windows.Forms.Label();
        this.lblSmartEquipment = new System.Windows.Forms.Label();
        this.lblSmartAutomation = new System.Windows.Forms.Label();
        this.lblSmartDecision = new System.Windows.Forms.Label();
        this.ordinaryGroup = new System.Windows.Forms.GroupBox();
        this.ordinaryScene = new DoubleBufferedPanel();
        this.lblOrdinaryInside = new System.Windows.Forms.Label();
        this.lblOrdinaryOutside = new System.Windows.Forms.Label();
        this.lblOrdinaryHumidity = new System.Windows.Forms.Label();
        this.lblOrdinarySoil = new System.Windows.Forms.Label();
        this.lblOrdinaryVent = new System.Windows.Forms.Label();
        this.lblOrdinaryDoor = new System.Windows.Forms.Label();
        this.lblOrdinaryEquipment = new System.Windows.Forms.Label();
        this.lblWorkerState = new System.Windows.Forms.Label();
        this.lblWorkerSchedule = new System.Windows.Forms.Label();
        this.logGroup = new System.Windows.Forms.GroupBox();
        this.logBox = new System.Windows.Forms.TextBox();
        this.simulationTimer = new System.Windows.Forms.Timer(this.components);
        this.animationTimer = new System.Windows.Forms.Timer(this.components);
        ((System.ComponentModel.ISupportInitialize)(this.timeTrack)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.speedTrack)).BeginInit();
        this.environmentGroup.SuspendLayout();
        this.smartGroup.SuspendLayout();
        this.ordinaryGroup.SuspendLayout();
        this.logGroup.SuspendLayout();
        this.SuspendLayout();

        // 
        // environmentGroup
        // 
        this.environmentGroup.Controls.Add(this.lblSeason);
        this.environmentGroup.Controls.Add(this.lblDay);
        this.environmentGroup.Controls.Add(this.lblTime);
        this.environmentGroup.Controls.Add(this.lblPart);
        this.environmentGroup.Controls.Add(this.lblWeather);
        this.environmentGroup.Controls.Add(this.lblOutsideTemp);
        this.environmentGroup.Controls.Add(this.timeCaption);
        this.environmentGroup.Controls.Add(this.timeTrack);
        this.environmentGroup.Controls.Add(this.speedCaption);
        this.environmentGroup.Controls.Add(this.speedTrack);
        this.environmentGroup.Controls.Add(this.lblSpeedValue);
        this.environmentGroup.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.environmentGroup.Location = new System.Drawing.Point(12, 8);
        this.environmentGroup.Name = "environmentGroup";
        this.environmentGroup.Size = new System.Drawing.Size(1356, 112);
        this.environmentGroup.TabIndex = 0;
        this.environmentGroup.TabStop = false;
        this.environmentGroup.Text = "Внешняя среда и время симуляции";

        // 
        // lblSeason
        // 
        this.lblSeason.AutoSize = false;
        this.lblSeason.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblSeason.ForeColor = System.Drawing.Color.FromArgb(35, 58, 77);
        this.lblSeason.Location = new System.Drawing.Point(15, 24);
        this.lblSeason.Name = "lblSeason";
        this.lblSeason.Size = new System.Drawing.Size(120, 24);
        this.lblSeason.TabIndex = 0;
        this.lblSeason.Text = "Сезон: —";
        this.lblSeason.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // lblDay
        // 
        this.lblDay.AutoSize = false;
        this.lblDay.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblDay.ForeColor = System.Drawing.Color.FromArgb(35, 58, 77);
        this.lblDay.Location = new System.Drawing.Point(145, 24);
        this.lblDay.Name = "lblDay";
        this.lblDay.Size = new System.Drawing.Size(90, 24);
        this.lblDay.TabIndex = 1;
        this.lblDay.Text = "День: 1";
        this.lblDay.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // lblTime
        // 
        this.lblTime.AutoSize = false;
        this.lblTime.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTime.ForeColor = System.Drawing.Color.FromArgb(35, 58, 77);
        this.lblTime.Location = new System.Drawing.Point(245, 24);
        this.lblTime.Name = "lblTime";
        this.lblTime.Size = new System.Drawing.Size(135, 24);
        this.lblTime.TabIndex = 2;
        this.lblTime.Text = "Время: 05:45";
        this.lblTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // lblPart
        // 
        this.lblPart.AutoSize = false;
        this.lblPart.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblPart.ForeColor = System.Drawing.Color.FromArgb(35, 58, 77);
        this.lblPart.Location = new System.Drawing.Point(385, 24);
        this.lblPart.Name = "lblPart";
        this.lblPart.Size = new System.Drawing.Size(120, 24);
        this.lblPart.TabIndex = 3;
        this.lblPart.Text = "Период: утро";
        this.lblPart.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // lblWeather
        // 
        this.lblWeather.AutoSize = false;
        this.lblWeather.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblWeather.ForeColor = System.Drawing.Color.FromArgb(35, 58, 77);
        this.lblWeather.Location = new System.Drawing.Point(510, 24);
        this.lblWeather.Name = "lblWeather";
        this.lblWeather.Size = new System.Drawing.Size(155, 24);
        this.lblWeather.TabIndex = 4;
        this.lblWeather.Text = "Погода: —";
        this.lblWeather.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // lblOutsideTemp
        // 
        this.lblOutsideTemp.AutoSize = false;
        this.lblOutsideTemp.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblOutsideTemp.ForeColor = System.Drawing.Color.FromArgb(35, 58, 77);
        this.lblOutsideTemp.Location = new System.Drawing.Point(675, 24);
        this.lblOutsideTemp.Name = "lblOutsideTemp";
        this.lblOutsideTemp.Size = new System.Drawing.Size(170, 24);
        this.lblOutsideTemp.TabIndex = 5;
        this.lblOutsideTemp.Text = "Снаружи: — °C";
        this.lblOutsideTemp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // timeCaption
        // 
        this.timeCaption.AutoSize = true;
        this.timeCaption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.timeCaption.Location = new System.Drawing.Point(15, 63);
        this.timeCaption.Name = "timeCaption";
        this.timeCaption.Size = new System.Drawing.Size(0, 15);
        this.timeCaption.TabIndex = 6;
        this.timeCaption.Text = "Время суток";

        // 
        // timeTrack
        // 
        this.timeTrack.AutoSize = false;
        this.timeTrack.LargeChange = 4;
        this.timeTrack.Location = new System.Drawing.Point(115, 52);
        this.timeTrack.Maximum = 95;
        this.timeTrack.Minimum = 0;
        this.timeTrack.Name = "timeTrack";
        this.timeTrack.Size = new System.Drawing.Size(565, 45);
        this.timeTrack.SmallChange = 1;
        this.timeTrack.TabIndex = 7;
        this.timeTrack.TickFrequency = 12;
        this.timeTrack.Value = 23;
        this.timeTrack.ValueChanged += new System.EventHandler(this.TimeTrack_ValueChanged);

        // 
        // speedCaption
        // 
        this.speedCaption.AutoSize = true;
        this.speedCaption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.speedCaption.Location = new System.Drawing.Point(735, 63);
        this.speedCaption.Name = "speedCaption";
        this.speedCaption.Size = new System.Drawing.Size(0, 15);
        this.speedCaption.TabIndex = 8;
        this.speedCaption.Text = "Скорость";

        // 
        // speedTrack
        // 
        this.speedTrack.AutoSize = false;
        this.speedTrack.Location = new System.Drawing.Point(820, 52);
        this.speedTrack.Maximum = 20;
        this.speedTrack.Minimum = 1;
        this.speedTrack.Name = "speedTrack";
        this.speedTrack.Size = new System.Drawing.Size(360, 45);
        this.speedTrack.TabIndex = 9;
        this.speedTrack.TickFrequency = 2;
        this.speedTrack.Value = 8;
        this.speedTrack.ValueChanged += new System.EventHandler(this.SpeedTrack_ValueChanged);

        // 
        // lblSpeedValue
        // 
        this.lblSpeedValue.AutoSize = false;
        this.lblSpeedValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblSpeedValue.ForeColor = System.Drawing.Color.FromArgb(35, 58, 77);
        this.lblSpeedValue.Location = new System.Drawing.Point(1190, 63);
        this.lblSpeedValue.Name = "lblSpeedValue";
        this.lblSpeedValue.Size = new System.Drawing.Size(60, 24);
        this.lblSpeedValue.TabIndex = 10;
        this.lblSpeedValue.Text = "×8";
        this.lblSpeedValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // smartGroup
        // 
        this.smartGroup.Controls.Add(this.smartScene);
        this.smartGroup.Controls.Add(this.lblSmartInside);
        this.smartGroup.Controls.Add(this.lblSmartOutside);
        this.smartGroup.Controls.Add(this.lblSmartHumidity);
        this.smartGroup.Controls.Add(this.lblSmartSoil);
        this.smartGroup.Controls.Add(this.lblSmartVent);
        this.smartGroup.Controls.Add(this.lblSmartDoor);
        this.smartGroup.Controls.Add(this.lblSmartEquipment);
        this.smartGroup.Controls.Add(this.lblSmartAutomation);
        this.smartGroup.Controls.Add(this.lblSmartDecision);
        this.smartGroup.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.smartGroup.Location = new System.Drawing.Point(12, 128);
        this.smartGroup.Name = "smartGroup";
        this.smartGroup.Size = new System.Drawing.Size(670, 550);
        this.smartGroup.TabIndex = 1;
        this.smartGroup.TabStop = false;
        this.smartGroup.Text = "УМНАЯ ТЕПЛИЦА — автоматическое управление оборудованием";

        // 
        // smartScene
        // 
        this.smartScene.BackColor = System.Drawing.Color.SteelBlue;
        this.smartScene.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.smartScene.Location = new System.Drawing.Point(12, 26);
        this.smartScene.Name = "smartScene";
        this.smartScene.Size = new System.Drawing.Size(640, 315);
        this.smartScene.TabIndex = 0;
        this.smartScene.Paint += new System.Windows.Forms.PaintEventHandler(this.SmartScene_Paint);

        // 
        // lblSmartInside
        // 
        this.lblSmartInside.AutoSize = false;
        this.lblSmartInside.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblSmartInside.ForeColor = System.Drawing.Color.FromArgb(42, 57, 69);
        this.lblSmartInside.Location = new System.Drawing.Point(15, 348);
        this.lblSmartInside.Name = "lblSmartInside";
        this.lblSmartInside.Size = new System.Drawing.Size(180, 22);
        this.lblSmartInside.TabIndex = 1;
        this.lblSmartInside.Text = "Внутри: —";
        this.lblSmartInside.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // lblSmartOutside
        // 
        this.lblSmartOutside.AutoSize = false;
        this.lblSmartOutside.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblSmartOutside.ForeColor = System.Drawing.Color.FromArgb(42, 57, 69);
        this.lblSmartOutside.Location = new System.Drawing.Point(215, 348);
        this.lblSmartOutside.Name = "lblSmartOutside";
        this.lblSmartOutside.Size = new System.Drawing.Size(180, 22);
        this.lblSmartOutside.TabIndex = 2;
        this.lblSmartOutside.Text = "Снаружи: —";
        this.lblSmartOutside.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // lblSmartHumidity
        // 
        this.lblSmartHumidity.AutoSize = false;
        this.lblSmartHumidity.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblSmartHumidity.ForeColor = System.Drawing.Color.FromArgb(42, 57, 69);
        this.lblSmartHumidity.Location = new System.Drawing.Point(420, 348);
        this.lblSmartHumidity.Name = "lblSmartHumidity";
        this.lblSmartHumidity.Size = new System.Drawing.Size(200, 22);
        this.lblSmartHumidity.TabIndex = 3;
        this.lblSmartHumidity.Text = "Воздух: —";
        this.lblSmartHumidity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // lblSmartSoil
        // 
        this.lblSmartSoil.AutoSize = false;
        this.lblSmartSoil.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblSmartSoil.ForeColor = System.Drawing.Color.FromArgb(42, 57, 69);
        this.lblSmartSoil.Location = new System.Drawing.Point(15, 372);
        this.lblSmartSoil.Name = "lblSmartSoil";
        this.lblSmartSoil.Size = new System.Drawing.Size(180, 22);
        this.lblSmartSoil.TabIndex = 4;
        this.lblSmartSoil.Text = "Почва: —";
        this.lblSmartSoil.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // lblSmartVent
        // 
        this.lblSmartVent.AutoSize = false;
        this.lblSmartVent.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblSmartVent.ForeColor = System.Drawing.Color.FromArgb(42, 57, 69);
        this.lblSmartVent.Location = new System.Drawing.Point(215, 372);
        this.lblSmartVent.Name = "lblSmartVent";
        this.lblSmartVent.Size = new System.Drawing.Size(180, 22);
        this.lblSmartVent.TabIndex = 5;
        this.lblSmartVent.Text = "Форточки: —";
        this.lblSmartVent.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // lblSmartDoor
        // 
        this.lblSmartDoor.AutoSize = false;
        this.lblSmartDoor.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblSmartDoor.ForeColor = System.Drawing.Color.FromArgb(42, 57, 69);
        this.lblSmartDoor.Location = new System.Drawing.Point(420, 372);
        this.lblSmartDoor.Name = "lblSmartDoor";
        this.lblSmartDoor.Size = new System.Drawing.Size(200, 22);
        this.lblSmartDoor.TabIndex = 6;
        this.lblSmartDoor.Text = "Дверь: —";
        this.lblSmartDoor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // lblSmartEquipment
        // 
        this.lblSmartEquipment.AutoSize = false;
        this.lblSmartEquipment.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblSmartEquipment.ForeColor = System.Drawing.Color.FromArgb(42, 57, 69);
        this.lblSmartEquipment.Location = new System.Drawing.Point(15, 397);
        this.lblSmartEquipment.Name = "lblSmartEquipment";
        this.lblSmartEquipment.Size = new System.Drawing.Size(625, 22);
        this.lblSmartEquipment.TabIndex = 7;
        this.lblSmartEquipment.Text = "Свет / подогрев / капельный полив: —";
        this.lblSmartEquipment.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // lblSmartAutomation
        // 
        this.lblSmartAutomation.AutoSize = false;
        this.lblSmartAutomation.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblSmartAutomation.ForeColor = System.Drawing.Color.FromArgb(42, 57, 69);
        this.lblSmartAutomation.Location = new System.Drawing.Point(15, 432);
        this.lblSmartAutomation.Name = "lblSmartAutomation";
        this.lblSmartAutomation.Size = new System.Drawing.Size(625, 22);
        this.lblSmartAutomation.TabIndex = 8;
        this.lblSmartAutomation.Text = "Автоматическое управление активно: климат, вентиляция, свет, отопление и полив";
        this.lblSmartAutomation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // lblSmartDecision
        // 
        this.lblSmartDecision.AutoSize = false;
        this.lblSmartDecision.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblSmartDecision.ForeColor = System.Drawing.Color.FromArgb(42, 57, 69);
        this.lblSmartDecision.Location = new System.Drawing.Point(15, 461);
        this.lblSmartDecision.Name = "lblSmartDecision";
        this.lblSmartDecision.Size = new System.Drawing.Size(625, 22);
        this.lblSmartDecision.TabIndex = 9;
        this.lblSmartDecision.Text = "Решение автоматики: —";
        this.lblSmartDecision.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // ordinaryGroup
        // 
        this.ordinaryGroup.Controls.Add(this.ordinaryScene);
        this.ordinaryGroup.Controls.Add(this.lblOrdinaryInside);
        this.ordinaryGroup.Controls.Add(this.lblOrdinaryOutside);
        this.ordinaryGroup.Controls.Add(this.lblOrdinaryHumidity);
        this.ordinaryGroup.Controls.Add(this.lblOrdinarySoil);
        this.ordinaryGroup.Controls.Add(this.lblOrdinaryVent);
        this.ordinaryGroup.Controls.Add(this.lblOrdinaryDoor);
        this.ordinaryGroup.Controls.Add(this.lblOrdinaryEquipment);
        this.ordinaryGroup.Controls.Add(this.lblWorkerState);
        this.ordinaryGroup.Controls.Add(this.lblWorkerSchedule);
        this.ordinaryGroup.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.ordinaryGroup.Location = new System.Drawing.Point(696, 128);
        this.ordinaryGroup.Name = "ordinaryGroup";
        this.ordinaryGroup.Size = new System.Drawing.Size(672, 550);
        this.ordinaryGroup.TabIndex = 2;
        this.ordinaryGroup.TabStop = false;
        this.ordinaryGroup.Text = "ОБЫЧНАЯ ТЕПЛИЦА — обслуживание человеком";

        // 
        // ordinaryScene
        // 
        this.ordinaryScene.BackColor = System.Drawing.Color.SteelBlue;
        this.ordinaryScene.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.ordinaryScene.Location = new System.Drawing.Point(12, 26);
        this.ordinaryScene.Name = "ordinaryScene";
        this.ordinaryScene.Size = new System.Drawing.Size(642, 315);
        this.ordinaryScene.TabIndex = 0;
        this.ordinaryScene.Paint += new System.Windows.Forms.PaintEventHandler(this.OrdinaryScene_Paint);

        // 
        // lblOrdinaryInside
        // 
        this.lblOrdinaryInside.AutoSize = false;
        this.lblOrdinaryInside.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblOrdinaryInside.ForeColor = System.Drawing.Color.FromArgb(42, 57, 69);
        this.lblOrdinaryInside.Location = new System.Drawing.Point(15, 348);
        this.lblOrdinaryInside.Name = "lblOrdinaryInside";
        this.lblOrdinaryInside.Size = new System.Drawing.Size(180, 22);
        this.lblOrdinaryInside.TabIndex = 1;
        this.lblOrdinaryInside.Text = "Внутри: —";
        this.lblOrdinaryInside.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // lblOrdinaryOutside
        // 
        this.lblOrdinaryOutside.AutoSize = false;
        this.lblOrdinaryOutside.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblOrdinaryOutside.ForeColor = System.Drawing.Color.FromArgb(42, 57, 69);
        this.lblOrdinaryOutside.Location = new System.Drawing.Point(215, 348);
        this.lblOrdinaryOutside.Name = "lblOrdinaryOutside";
        this.lblOrdinaryOutside.Size = new System.Drawing.Size(180, 22);
        this.lblOrdinaryOutside.TabIndex = 2;
        this.lblOrdinaryOutside.Text = "Снаружи: —";
        this.lblOrdinaryOutside.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // lblOrdinaryHumidity
        // 
        this.lblOrdinaryHumidity.AutoSize = false;
        this.lblOrdinaryHumidity.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblOrdinaryHumidity.ForeColor = System.Drawing.Color.FromArgb(42, 57, 69);
        this.lblOrdinaryHumidity.Location = new System.Drawing.Point(420, 348);
        this.lblOrdinaryHumidity.Name = "lblOrdinaryHumidity";
        this.lblOrdinaryHumidity.Size = new System.Drawing.Size(205, 22);
        this.lblOrdinaryHumidity.TabIndex = 3;
        this.lblOrdinaryHumidity.Text = "Воздух: —";
        this.lblOrdinaryHumidity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // lblOrdinarySoil
        // 
        this.lblOrdinarySoil.AutoSize = false;
        this.lblOrdinarySoil.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblOrdinarySoil.ForeColor = System.Drawing.Color.FromArgb(42, 57, 69);
        this.lblOrdinarySoil.Location = new System.Drawing.Point(15, 372);
        this.lblOrdinarySoil.Name = "lblOrdinarySoil";
        this.lblOrdinarySoil.Size = new System.Drawing.Size(180, 22);
        this.lblOrdinarySoil.TabIndex = 4;
        this.lblOrdinarySoil.Text = "Почва: —";
        this.lblOrdinarySoil.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // lblOrdinaryVent
        // 
        this.lblOrdinaryVent.AutoSize = false;
        this.lblOrdinaryVent.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblOrdinaryVent.ForeColor = System.Drawing.Color.FromArgb(42, 57, 69);
        this.lblOrdinaryVent.Location = new System.Drawing.Point(215, 372);
        this.lblOrdinaryVent.Name = "lblOrdinaryVent";
        this.lblOrdinaryVent.Size = new System.Drawing.Size(180, 22);
        this.lblOrdinaryVent.TabIndex = 5;
        this.lblOrdinaryVent.Text = "Форточки: —";
        this.lblOrdinaryVent.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // lblOrdinaryDoor
        // 
        this.lblOrdinaryDoor.AutoSize = false;
        this.lblOrdinaryDoor.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblOrdinaryDoor.ForeColor = System.Drawing.Color.FromArgb(42, 57, 69);
        this.lblOrdinaryDoor.Location = new System.Drawing.Point(420, 372);
        this.lblOrdinaryDoor.Name = "lblOrdinaryDoor";
        this.lblOrdinaryDoor.Size = new System.Drawing.Size(205, 22);
        this.lblOrdinaryDoor.TabIndex = 6;
        this.lblOrdinaryDoor.Text = "Дверь: —";
        this.lblOrdinaryDoor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // lblOrdinaryEquipment
        // 
        this.lblOrdinaryEquipment.AutoSize = false;
        this.lblOrdinaryEquipment.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblOrdinaryEquipment.ForeColor = System.Drawing.Color.FromArgb(42, 57, 69);
        this.lblOrdinaryEquipment.Location = new System.Drawing.Point(15, 397);
        this.lblOrdinaryEquipment.Name = "lblOrdinaryEquipment";
        this.lblOrdinaryEquipment.Size = new System.Drawing.Size(625, 22);
        this.lblOrdinaryEquipment.TabIndex = 7;
        this.lblOrdinaryEquipment.Text = "Свет / обогреватель: —";
        this.lblOrdinaryEquipment.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // lblWorkerState
        // 
        this.lblWorkerState.AutoSize = false;
        this.lblWorkerState.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblWorkerState.ForeColor = System.Drawing.Color.FromArgb(42, 57, 69);
        this.lblWorkerState.Location = new System.Drawing.Point(15, 430);
        this.lblWorkerState.Name = "lblWorkerState";
        this.lblWorkerState.Size = new System.Drawing.Size(625, 22);
        this.lblWorkerState.TabIndex = 8;
        this.lblWorkerState.Text = "Работник: вне теплицы";
        this.lblWorkerState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // lblWorkerSchedule
        // 
        this.lblWorkerSchedule.AutoSize = false;
        this.lblWorkerSchedule.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblWorkerSchedule.ForeColor = System.Drawing.Color.FromArgb(42, 57, 69);
        this.lblWorkerSchedule.Location = new System.Drawing.Point(15, 461);
        this.lblWorkerSchedule.Name = "lblWorkerSchedule";
        this.lblWorkerSchedule.Size = new System.Drawing.Size(625, 22);
        this.lblWorkerSchedule.TabIndex = 9;
        this.lblWorkerSchedule.Text = "График: утренний визит 06:00 · закрытие и отключение 20:00";
        this.lblWorkerSchedule.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // logGroup
        // 
        this.logGroup.Controls.Add(this.logBox);
        this.logGroup.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.logGroup.Location = new System.Drawing.Point(12, 687);
        this.logGroup.Name = "logGroup";
        this.logGroup.Size = new System.Drawing.Size(1356, 229);
        this.logGroup.TabIndex = 3;
        this.logGroup.TabStop = false;
        this.logGroup.Text = "Журнал событий обеих теплиц и внешней среды";

        // 
        // logBox
        // 
        this.logBox.BackColor = System.Drawing.Color.FromArgb(250, 252, 255);
        this.logBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.logBox.Dock = System.Windows.Forms.DockStyle.Fill;
        this.logBox.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.logBox.ForeColor = System.Drawing.Color.FromArgb(34, 48, 60);
        this.logBox.Location = new System.Drawing.Point(3, 23);
        this.logBox.Multiline = true;
        this.logBox.Name = "logBox";
        this.logBox.ReadOnly = true;
        this.logBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.logBox.Size = new System.Drawing.Size(1350, 203);
        this.logBox.TabIndex = 0;

        // 
        // simulationTimer
        // 
        this.simulationTimer.Interval = 200;
        this.simulationTimer.Tick += new System.EventHandler(this.SimulationTimer_Tick);
        // 
        // animationTimer
        // 
        this.animationTimer.Interval = 50;
        this.animationTimer.Tick += new System.EventHandler(this.AnimationTimer_Tick);
        // 
        // MainForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(235, 241, 246);
        this.ClientSize = new System.Drawing.Size(1380, 930);
        this.Controls.Add(this.environmentGroup);
        this.Controls.Add(this.smartGroup);
        this.Controls.Add(this.ordinaryGroup);
        this.Controls.Add(this.logGroup);
        this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Модель работы умной и обычной теплиц";
        this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MainForm_FormClosed);
        ((System.ComponentModel.ISupportInitialize)(this.timeTrack)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.speedTrack)).EndInit();
        this.environmentGroup.ResumeLayout(false);
        this.smartGroup.ResumeLayout(false);
        this.ordinaryGroup.ResumeLayout(false);
        this.logGroup.ResumeLayout(false);
        this.environmentGroup.PerformLayout();
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.GroupBox environmentGroup;
    private System.Windows.Forms.Label lblSeason;
    private System.Windows.Forms.Label lblDay;
    private System.Windows.Forms.Label lblTime;
    private System.Windows.Forms.Label lblPart;
    private System.Windows.Forms.Label lblWeather;
    private System.Windows.Forms.Label lblOutsideTemp;
    private System.Windows.Forms.Label timeCaption;
    private System.Windows.Forms.TrackBar timeTrack;
    private System.Windows.Forms.Label speedCaption;
    private System.Windows.Forms.TrackBar speedTrack;
    private System.Windows.Forms.Label lblSpeedValue;
    private System.Windows.Forms.GroupBox smartGroup;
    private DoubleBufferedPanel smartScene;
    private System.Windows.Forms.Label lblSmartInside;
    private System.Windows.Forms.Label lblSmartOutside;
    private System.Windows.Forms.Label lblSmartHumidity;
    private System.Windows.Forms.Label lblSmartSoil;
    private System.Windows.Forms.Label lblSmartVent;
    private System.Windows.Forms.Label lblSmartDoor;
    private System.Windows.Forms.Label lblSmartEquipment;
    private System.Windows.Forms.Label lblSmartAutomation;
    private System.Windows.Forms.Label lblSmartDecision;
    private System.Windows.Forms.GroupBox ordinaryGroup;
    private DoubleBufferedPanel ordinaryScene;
    private System.Windows.Forms.Label lblOrdinaryInside;
    private System.Windows.Forms.Label lblOrdinaryOutside;
    private System.Windows.Forms.Label lblOrdinaryHumidity;
    private System.Windows.Forms.Label lblOrdinarySoil;
    private System.Windows.Forms.Label lblOrdinaryVent;
    private System.Windows.Forms.Label lblOrdinaryDoor;
    private System.Windows.Forms.Label lblOrdinaryEquipment;
    private System.Windows.Forms.Label lblWorkerState;
    private System.Windows.Forms.Label lblWorkerSchedule;
    private System.Windows.Forms.GroupBox logGroup;
    private System.Windows.Forms.TextBox logBox;
    private System.Windows.Forms.Timer simulationTimer;
    private System.Windows.Forms.Timer animationTimer;
}
