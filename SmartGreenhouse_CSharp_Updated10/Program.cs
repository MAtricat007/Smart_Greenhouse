using System.Windows.Forms;

namespace SmartGreenhouse;

internal static class Program
{
    private static Season _selectedSeason = Season.Spring;

    /// <summary>Сезон, выбранный пользователем в стартовом диалоге.</summary>
    public static Season SelectedSeason => _selectedSeason;

    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        if (!AskSeason())
            return;

        Application.Run(new MainForm(_selectedSeason));
    }

    private static bool AskSeason()
    {
        using var seasonDialog = new SeasonSelectionForm();
        if (seasonDialog.ShowDialog() != DialogResult.OK)
            return false;

        _selectedSeason = seasonDialog.SelectedSeason;
        return true;
    }
}
