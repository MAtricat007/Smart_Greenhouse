namespace SmartGreenhouse;

/// <summary>Русскоязычные подписи для перечислений.</summary>
public static class DisplayNames
{
    private static readonly Dictionary<Season, string> SeasonNames = new()
    {
        [Season.Spring] = "весна",
        [Season.Summer] = "лето",
        [Season.Autumn] = "осень",
        [Season.Winter] = "зима"
    };

    private static readonly Dictionary<WeatherType, string> WeatherNames = new()
    {
        [WeatherType.Rain] = "дождь",
        [WeatherType.Snow] = "снегопад",
        [WeatherType.Sunny] = "солнечно"
    };

    private static readonly Dictionary<DayPart, string> DayPartNames = new()
    {
        [DayPart.Morning] = "утро",
        [DayPart.Day] = "день",
        [DayPart.Evening] = "вечер",
        [DayPart.Night] = "ночь"
    };

    public static string UnknownText { get; } = "—";

    public static string SeasonText(Season season) =>
        SeasonNames.TryGetValue(season, out string? text) ? text : UnknownText;

    public static string WeatherText(WeatherType weather) =>
        WeatherNames.TryGetValue(weather, out string? text) ? text : UnknownText;

    public static string DayPartText(DayPart part) =>
        DayPartNames.TryGetValue(part, out string? text) ? text : UnknownText;

    public static string OnOffText(bool value) => value ? "ВКЛ" : "ВЫКЛ";
}
