using System.Globalization;

namespace MyPortfolio.Components;

public static class Fx
{
    /// <summary>Inline style that sets the reveal delay (seconds), always with a '.' decimal separator.</summary>
    public static string D(double seconds) =>
        "--d:" + seconds.ToString("0.###", CultureInfo.InvariantCulture) + "s";
}
