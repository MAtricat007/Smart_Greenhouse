using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SmartGreenhouse;

// Часть главной формы, отвечающая только за рисование сцены. Логика модели здесь не меняется.
public sealed partial class MainForm
{
    private Color SkyColor(EnvironmentSnapshot environment)
    {
        bool night = environment.IsNight;

        // Зимняя палитра зависит только от сезона и времени суток.
        // Сам снегопад отображается исключительно отдельными снежинками.
        if (environment.Season == Season.Winter)
        {
            if (night) return Color.FromArgb(35, 51, 75);
            if (environment.Hour >= 18) return Color.FromArgb(97, 112, 143);
            return Color.FromArgb(139, 174, 202);
        }

        if (night)
        {
            if (environment.Weather == WeatherType.Rain) return Color.FromArgb(33, 49, 70);
            return Color.FromArgb(20, 38, 72);
        }
        if (environment.Weather == WeatherType.Rain) return Color.FromArgb(82, 116, 145);
        if (environment.Hour >= 6 && environment.Hour < 18) return Color.FromArgb(73, 166, 222);
        if (environment.Hour >= 18 && environment.Hour < 20) return Color.FromArgb(111, 100, 164);
        return Color.FromArgb(65, 119, 174);
    }

    private static void ConfigurePixelGraphics(Graphics g)
    {
        g.InterpolationMode = InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode = PixelOffsetMode.Half;
        g.SmoothingMode = SmoothingMode.None;
        g.CompositingMode = CompositingMode.SourceOver;
    }

    private void PaintScene(object? sender, PaintEventArgs e, Greenhouse greenhouse,
        GreenhouseVisual visual, bool isSmart)
    {
        Graphics g = e.Graphics;
        ConfigurePixelGraphics(g);
        EnvironmentSnapshot environment = _environment.Current;
        g.Clear(SkyColor(environment));

        GraphicsState saved = g.Save();
        if (sender is Control panel)
            g.ScaleTransform(panel.ClientSize.Width / 760.0f, panel.ClientSize.Height / 500.0f);
        DrawBackground(g, environment);
        DrawGreenhouse(g, greenhouse, visual, isSmart);
        DrawWeatherOverlay(g, environment);
        DrawSceneBanner(g, isSmart ? "УМНАЯ ТЕПЛИЦА" : "ОБЫЧНАЯ ТЕПЛИЦА",
            isSmart ? "АВТОМАТИЧЕСКОЕ УПРАВЛЕНИЕ" : (_worker.IsAtWork ? "РАБОТНИК НА МЕСТЕ" : "ОБСЛУЖИВАНИЕ ПО ГРАФИКУ"));
        g.Restore(saved);
    }

    private void DrawBackground(Graphics g, EnvironmentSnapshot environment)
    {
        bool night = environment.IsNight;
        bool winter = environment.Season == Season.Winter;
        bool autumn = environment.Season == Season.Autumn;

        if (night)
        {
            using var starBrush = new SolidBrush(Color.FromArgb(235, 245, 255));
            for (int i = 0; i < 40; i++)
            {
                int sx = (i * 73 + 29) % 730;
                int sy = (i * 41 + 19) % 120;
                g.FillRectangle(starBrush, sx, sy, 3, 3);
            }
            g.DrawImage(_moonSprite, new Rectangle(610, 25, 64, 64));
        }
        else if (environment.Weather != WeatherType.Rain)
        {
            g.DrawImage(_sunSprite, new Rectangle(610, 25, 64, 64));
        }

        // Снегопад не перекрашивает сцену: зимние текстуры сохраняются и в ясную погоду.
        // Отличительный эффект снегопада добавляется только в DrawWeatherOverlay.
        if (environment.Weather == WeatherType.Rain && !winter)
        {
            DrawCloud(g, 105, 44, Color.FromArgb(111, 128, 145));
            DrawCloud(g, 430, 30, Color.FromArgb(126, 140, 154));
        }
        else if (!night)
        {
            Color cloudColor = winter
                ? Color.FromArgb(215, 228, 238)
                : Color.FromArgb(205, 231, 243);
            DrawCloud(g, 105, 54, cloudColor);
            DrawCloud(g, 430, 35, cloudColor);
        }

        using (var hill = new SolidBrush(winter
                   ? Color.FromArgb(194, 211, 224)
                   : autumn ? Color.FromArgb(113, 113, 62) : Color.FromArgb(60, 125, 82)))
            g.FillRectangle(hill, 0, 155, 760, 80);

        for (int i = 0; i < 10; i++)
        {
            int x = i * 82 - 10;
            using var trunk = new SolidBrush(winter
                ? Color.FromArgb(87, 94, 108)
                : Color.FromArgb(108, 76, 42));
            g.FillRectangle(trunk, x + 17, 190, 10, 42);

            if (winter)
            {
                // Зимние хвойные деревья со снежными уступами — независимо от снегопада.
                using var pineDark = new SolidBrush(i % 2 == 0
                    ? Color.FromArgb(45, 83, 105) : Color.FromArgb(57, 96, 116));
                using var pineLight = new SolidBrush(Color.FromArgb(81, 124, 145));
                Point[] lower = { new(x + 1, 194), new(x + 22, 151), new(x + 43, 194) };
                Point[] middle = { new(x + 5, 180), new(x + 22, 139), new(x + 39, 180) };
                Point[] upper = { new(x + 10, 163), new(x + 22, 130), new(x + 34, 163) };
                g.FillPolygon(pineDark, lower);
                g.FillPolygon(pineLight, middle);
                g.FillPolygon(pineDark, upper);
                using var snowCap = new SolidBrush(Color.FromArgb(235, 245, 250));
                g.FillRectangle(snowCap, x + 20, 130, 5, 5);
                g.FillRectangle(snowCap, x + 11, 161, 8, 4);
                g.FillRectangle(snowCap, x + 23, 177, 12, 4);
            }
            else
            {
                Color foliageColor = autumn
                    ? (i % 3 == 0 ? Color.FromArgb(195, 62, 45)
                        : i % 3 == 1 ? Color.FromArgb(231, 113, 35)
                        : Color.FromArgb(232, 190, 43))
                    : (i % 2 == 0 ? Color.FromArgb(41, 113, 57) : Color.FromArgb(54, 139, 65));
                using var foliage = new SolidBrush(foliageColor);
                g.FillRectangle(foliage, x + 2, 163, 40, 38);
                g.FillRectangle(foliage, x + 9, 151, 26, 23);
                if (autumn)
                {
                    using var leafHighlight = new SolidBrush(i % 3 == 0
                        ? Color.FromArgb(237, 113, 53)
                        : i % 3 == 1 ? Color.FromArgb(245, 175, 40) : Color.FromArgb(213, 74, 38));
                    g.FillRectangle(leafHighlight, x + 7, 169, 9, 7);
                    g.FillRectangle(leafHighlight, x + 27, 158, 8, 8);
                    g.FillRectangle(leafHighlight, x + 18, 185, 10, 7);
                }
            }
        }

        DrawPixelGrass(g, new Rectangle(0, 430, 760, 70), winter);
        if (winter && environment.Weather == WeatherType.Snow)
            DrawSnowflakes(g); // Снегопад — только снежинки на фоне, зимняя палитра не меняется.
    }

    private static void DrawPixelGrass(Graphics g, Rectangle bounds, bool snowy)
    {
        using var grass = new SolidBrush(snowy ? Color.FromArgb(202, 216, 219) : Color.FromArgb(68, 157, 70));
        using var darkGrass = new SolidBrush(snowy ? Color.FromArgb(159, 180, 187) : Color.FromArgb(41, 116, 56));
        using var lightGrass = new SolidBrush(snowy ? Color.FromArgb(238, 245, 246) : Color.FromArgb(117, 187, 68));
        g.FillRectangle(grass, bounds);
        for (int x = bounds.X; x < bounds.Right; x += 18)
        {
            int offset = (x / 18) % 3;
            g.FillRectangle(darkGrass, x, bounds.Y + 5 + offset * 2, 8, 4);
            g.FillRectangle(lightGrass, x + 9, bounds.Y + 16 + offset * 3, 5, 4);
        }
    }

    private void DrawGreenhouse(Graphics g, Greenhouse greenhouse, GreenhouseVisual visual, bool isSmart)
    {
        var body = new Rectangle(70, 170, 620, 290);
        using var outline = new Pen(Color.FromArgb(27, 39, 46), 6);
        using var glass = new SolidBrush(Color.FromArgb(70, 174, 221, 221));
        using var roofBrush = new SolidBrush(Color.FromArgb(120, 126, 170, 185));
        using var frame = new Pen(Color.FromArgb(52, 72, 82), 4);
        using var interiorShade = new SolidBrush(Color.FromArgb(35, 235, 245, 225));

        g.FillRectangle(glass, body);
        g.DrawRectangle(outline, body);
        Point[] roof = { new(60, 170), new(380, 65), new(700, 170) };
        g.FillPolygon(roofBrush, roof);
        g.DrawPolygon(outline, roof);
        g.FillRectangle(interiorShade, 80, 178, 600, 275);

        for (int i = 0; i < 7; i++)
        {
            int xx = 88 + i * 97;
            g.DrawLine(frame, xx, 165, xx + 32, 156);
        }
        g.DrawLine(frame, 380, 65, 380, 458);
        g.DrawLine(frame, 180, 130, 180, 458);
        g.DrawLine(frame, 580, 130, 580, 458);
        g.DrawLine(frame, 70, 325, 690, 325);

        if (greenhouse.LightOn)
        {
            using var glow = new SolidBrush(Color.FromArgb(50, 255, 211, 72));
            g.FillRectangle(glow, 205, 220, 350, 190);
        }

        Bitmap vent = visual.VentProgress > 0.5 ? _ventOpenSprite : _ventClosedSprite;
        int ventDy = (int)(-18.0 * visual.VentProgress);
        g.DrawImage(vent, new Rectangle(210, 118 + ventDy, 110, 36));
        g.DrawImage(vent, new Rectangle(440, 118 + ventDy, 110, 36));

        Bitmap door = visual.Door.IsOpen ? _doorOpenSprite : _doorClosedSprite;
        int doorShift = (int)(18 * visual.Door.Progress);
        g.DrawImage(door, new Rectangle(344 + doorShift, 300, 72, 145));
        if (visual.Door.Progress > 0.0 && visual.Door.Progress < 1.0)
        {
            int alpha = (int)(115 - 70 * visual.Door.Progress);
            using var shade = new SolidBrush(Color.FromArgb(alpha, 25, 35, 42));
            g.FillRectangle(shade, 349, 305, 62, 132);
        }

        using var bed = new SolidBrush(Color.FromArgb(116, 73, 43));
        using var bedEdge = new Pen(Color.FromArgb(63, 42, 27), 4);
        g.FillRectangle(bed, 95, 414, 330, 37);
        g.DrawRectangle(bedEdge, 95, 414, 330, 37);
        g.FillRectangle(bed, 438, 414, 222, 37);
        g.DrawRectangle(bedEdge, 438, 414, 222, 37);

        foreach (PlantModel plant in visual.Plants)
        {
            int size = (int)(46.0 * plant.Growth);
            g.DrawImage(_plantSprite, new Rectangle(plant.X, plant.Y - size + 22, size, size));
        }

        Bitmap lamp = greenhouse.LightOn ? _lampOnSprite : _lampOffSprite;
        g.DrawImage(lamp, new Rectangle(255, 202, 64, 64));
        g.DrawImage(lamp, new Rectangle(348, 202, 64, 64));
        g.DrawImage(lamp, new Rectangle(441, 202, 64, 64));
        Bitmap heater = greenhouse.HeatingOn ? _heaterOnSprite : _heaterOffSprite;
        g.DrawImage(heater, new Rectangle(610, 305, 64, 64));

        // Кнопочная панель обычной теплицы: работник подходит к ней и нажимает кнопки.
        if (!isSmart)
            DrawWorkerControlPanel(g);

        // Видимые системы капельного полива установлены в обеих теплицах.
        // Текстура трубы остаётся на месте и в нерабочем состоянии, а вода появляется только при включении.
        g.DrawImage(_irrigationSprite, new Rectangle(115, 389, 166, 62));
        g.DrawImage(_irrigationSprite, new Rectangle(458, 389, 166, 62));
        if (visual.IsDripVisible)
        {
            DrawIrrigationDrops(g, 115, 389);
            DrawIrrigationDrops(g, 458, 389);
        }

        if (!isSmart && _worker.IsVisible)
            DrawWorker(g);
    }

    private void DrawWorkerControlPanel(Graphics g)
    {
        using var panel = new SolidBrush(Color.FromArgb(42, 56, 66));
        using var border = new Pen(Color.FromArgb(18, 28, 36), 3);
        using var redButton = new SolidBrush(_worker.IsPressingHeaterButton
            ? Color.FromArgb(255, 95, 55) : Color.FromArgb(183, 55, 45));
        using var ventButton = new SolidBrush(_worker.IsPressingVentButton
            ? Color.FromArgb(85, 226, 255) : Color.FromArgb(37, 152, 200));
        g.FillRectangle(panel, 655, 337, 30, 48);
        g.DrawRectangle(border, 655, 337, 30, 48);
        g.FillRectangle(redButton, 663, 344, 14, 11);
        g.FillRectangle(ventButton, 663, 364, 14, 11);
        using var tinyLine = new Pen(Color.FromArgb(188, 211, 222), 2);
        g.DrawLine(tinyLine, 660, 359, 680, 359);
    }

    private void DrawWorker(Graphics g)
    {
        int x = _worker.PositionX;
        int walkOffset = _worker.IsWalking && (_animationFrame % 2 == 0) ? 4 : 0;
        using var dark = new SolidBrush(Color.FromArgb(30, 42, 55));
        using var skin = new SolidBrush(Color.FromArgb(235, 181, 128));
        using var shirt = new SolidBrush(Color.FromArgb(235, 176, 48));
        using var trouser = new SolidBrush(Color.FromArgb(53, 80, 130));
        using var boot = new SolidBrush(Color.FromArgb(29, 38, 49));

        g.FillRectangle(dark, x - 18, 405, 36, 6);
        // Голова и волосы.
        g.FillRectangle(skin, x - 8, 334, 17, 18);
        g.FillRectangle(dark, x - 9, 331, 19, 7);
        g.FillRectangle(dark, x - 7, 328, 13, 4);
        // Корпус и одежда.
        g.FillRectangle(shirt, x - 13, 353, 26, 27);
        g.FillRectangle(dark, x - 14, 353, 4, 22);

        if (_worker.IsPressingHeaterButton)
        {
            // Длинное движение руки к кнопке включения/выключения обогревателя.
            g.FillRectangle(shirt, x + 8, 355, 20, 6);
            g.FillRectangle(skin, x + 25, 354, 27, 5);
            g.FillRectangle(skin, x + 48, 352, 7, 7);
        }
        else if (_worker.IsPressingVentButton)
        {
            // Короткое движение руки к отдельной кнопке открытия/закрытия форточек.
            g.FillRectangle(shirt, x + 8, 355, 9, 6);
            g.FillRectangle(skin, x + 15, 354, 14, 5);
            g.FillRectangle(skin, x + 27, 352, 7, 7);
        }
        else if (_worker.IsWatering)
        {
            g.FillRectangle(shirt, x + 7, 367, 9, 7);
            g.FillRectangle(skin, x + 12, 371, 9, 7);
            using var hose = new Pen(Color.FromArgb(43, 163, 218), 4);
            g.DrawLine(hose, x + 18, 376, x + 29, 390);
            using var drop = new SolidBrush(Color.DeepSkyBlue);
            g.FillRectangle(drop, x + 27, 391, 4, 7);
        }
        else
        {
            g.FillRectangle(shirt, x - 18, 359, 7, 17);
            g.FillRectangle(skin, x - 19, 373, 6, 5);
            g.FillRectangle(shirt, x + 11, 359, 7, 17);
            g.FillRectangle(skin, x + 13, 374, 6, 5);
        }

        g.FillRectangle(trouser, x - 11, 379, 9, 21 - walkOffset);
        g.FillRectangle(trouser, x + 2, 379, 9, 21 + walkOffset);
        g.FillRectangle(boot, x - 14, 398 - walkOffset, 14, 5);
        g.FillRectangle(boot, x + 2, 398 + walkOffset, 14, 5);
    }

    private void DrawIrrigationDrops(Graphics g, int x, int y)
    {
        using var drop = new SolidBrush(Color.FromArgb(30, 181, 255));
        using var highlight = new SolidBrush(Color.FromArgb(175, 232, 255));
        int offset = (_animationFrame / 2) % 4;
        int[] emitters = { 54, 77, 100, 123, 145 };
        foreach (int emitter in emitters)
        {
            g.FillRectangle(drop, x + emitter, y + 47 + offset, 4, 6);
            g.FillRectangle(highlight, x + emitter + 1, y + 47 + offset, 1, 3);
        }
    }

    private void DrawSnowflakes(Graphics g)
    {
        using var snow = new SolidBrush(Color.FromArgb(230, 250, 255));
        using var snowShade = new SolidBrush(Color.FromArgb(175, 211, 229));
        for (int i = 0; i < 44; i++)
        {
            int x = (i * 53 + 12 + (_animationFrame / 5 + i) % 11) % 755;
            int y = (i * 37 + 9 + _animationFrame * 2) % 470;
            g.FillRectangle(i % 3 == 0 ? snowShade : snow, x, y, 4, 4);
            if (i % 4 == 0)
                g.FillRectangle(snow, x - 2, y + 1, 8, 2);
        }
    }

    private void DrawWeatherOverlay(Graphics g, EnvironmentSnapshot environment)
    {
        if (environment.Weather != WeatherType.Rain) return;

        using var rain = new Pen(Color.FromArgb(170, 40, 115, 204), 3);
        for (int i = 0; i < 42; i++)
        {
            int x = (i * 57 + 21) % 755;
            int y = (i * 39 + 5) % 420;
            g.DrawLine(rain, x, y, x - 5, y + 12);
        }
    }

    private static void DrawSceneBanner(Graphics g, string title, string subtitle)
    {
        using var back = new SolidBrush(Color.FromArgb(180, 18, 28, 38));
        using var titleFont = new Font("Consolas", 16, FontStyle.Bold);
        using var subFont = new Font("Consolas", 9, FontStyle.Bold);
        g.FillRectangle(back, 16, 16, 305, 58);
        g.DrawString(title, titleFont, Brushes.White, 27, 22);
        g.DrawString(subtitle, subFont, Brushes.White, 27, 49);
    }

    private static void DrawCloud(Graphics g, int x, int y, Color color)
    {
        using var cloud = new SolidBrush(color);
        g.FillRectangle(cloud, x + 10, y + 12, 66, 18);
        g.FillRectangle(cloud, x + 24, y + 2, 28, 12);
        g.FillRectangle(cloud, x + 51, y + 7, 24, 12);
        g.FillRectangle(cloud, x, y + 18, 24, 10);
    }
}
