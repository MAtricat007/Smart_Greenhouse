using System.Drawing;
using System.Windows.Forms;

namespace SmartGreenhouse;

/// <summary>Стартовый диалог выбора сезона перед запуском симуляции.</summary>
public sealed class SeasonSelectionForm : Form
{
    private readonly ComboBox _seasonBox;
    private readonly Button _startButton;
    private readonly Button _cancelButton;

    public SeasonSelectionForm()
    {
        ConfigureWindow();

        _seasonBox = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Location = new Point(24, 66),
            Size = new Size(380, 32),
            Font = new Font("Segoe UI", 11F)
        };
        _startButton = new Button
        {
            Text = "Начать моделирование",
            Location = new Point(24, 125),
            Size = new Size(245, 38),
            DialogResult = DialogResult.OK
        };
        _cancelButton = new Button
        {
            Text = "Выход",
            Location = new Point(282, 125),
            Size = new Size(122, 38),
            DialogResult = DialogResult.Cancel
        };

        BuildControls();
    }

    public Season SelectedSeason => _seasonBox.SelectedIndex switch
    {
        1 => Season.Summer,
        2 => Season.Autumn,
        3 => Season.Winter,
        _ => Season.Spring
    };

    private void ConfigureWindow()
    {
        Text = "Выбор сезона";
        ClientSize = new Size(430, 205);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = true;
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(239, 244, 248);
    }

    private void BuildControls()
    {
        var title = new Label
        {
            Text = "Выберите сезон для моделирования",
            AutoSize = true,
            Location = new Point(20, 20),
            Font = new Font("Segoe UI", 12F, FontStyle.Bold)
        };
        Controls.Add(title);

        _seasonBox.Items.AddRange(new object[] { "Весна", "Лето", "Осень", "Зима" });
        _seasonBox.SelectedIndex = 0;
        Controls.Add(_seasonBox);

        Controls.Add(_startButton);
        Controls.Add(_cancelButton);
        AcceptButton = _startButton;
        CancelButton = _cancelButton;
    }
}
