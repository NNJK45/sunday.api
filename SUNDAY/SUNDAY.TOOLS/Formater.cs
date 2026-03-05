using System.Globalization;

namespace SUNDAY.TOOLS
{
    public static class Formater
    {
        public static string FormatPourcentage(double valeur)
        {
            return (valeur % 1 == 0)
                ? $"{(int)valeur} %"
                : $"{valeur.ToString("0.00", CultureInfo.InvariantCulture)} %";
        }
    }
}
