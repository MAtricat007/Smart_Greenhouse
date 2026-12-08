using System.ComponentModel;
using System.Windows.Forms;

namespace SmartGreenhouse;

/// <summary>
/// Панель с двойной буферизацией: на ней рисуются сцены теплиц без мерцания.
/// Вынесена в отдельный открытый класс, чтобы конструктор форм Visual Studio
/// мог создавать её на форме MainForm.
/// </summary>
public sealed class DoubleBufferedPanel : Panel
{
    private bool _configured;

    public DoubleBufferedPanel()
    {
        Configure();
    }

    [Browsable(false)]
    public bool IsConfigured => _configured;

    private void Configure()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        _configured = true;
    }
}
