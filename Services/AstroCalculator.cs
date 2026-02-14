using System;
using AstroDB.Models;
using System.Globalization;

namespace AstroDB.Services;

public static class AstroCalculator
{
    public static (double altitude, double azimuth, bool isVisible) CalculatePosition(AstroObject star, double latitude, double longitude, DateTime observationTime)
    {
        // 1. Парсим данные из модели
        
        double ra = ParseRightAscension(star.RightAscension); 
        double dec = ParseDeclination(star.Declination);     

        // 2. Считаем LST (Local Sidereal Time)
        double LST = CalculateLocalSiderealTime(observationTime, longitude);

        // 3. Часовой угол (HA)
        double HA = LST - ra;
        HA = HA * 15.0 * Math.PI / 180.0; // В радианы

        double lat = latitude * Math.PI / 180.0; // Широта в радианы

        // 4. Высота (Altitude)
        double sinAlt = Math.Sin(dec) * Math.Sin(lat) + Math.Cos(dec) * Math.Cos(lat) * Math.Cos(HA);
        double altitude = Math.Asin(sinAlt);

        // 5. Азимут (Azimuth)
        double cosA = (Math.Sin(dec) - Math.Sin(altitude) * Math.Sin(lat)) / (Math.Cos(altitude) * Math.Cos(lat));
        cosA = Math.Min(Math.Max(cosA, -1.0), 1.0); // Защита от переполнения
        double azimuth = Math.Acos(cosA);

        if (Math.Sin(HA) > 0)
        {
            azimuth = 2 * Math.PI - azimuth;
        }

        // В градусы
        altitude = altitude * 180.0 / Math.PI;
        azimuth = azimuth * 180.0 / Math.PI;

        // Рефракция (преломление света в атмосфере)
        if (altitude >= 0)
        {
            altitude += 0.0167 / Math.Tan((altitude + 10.3 / (altitude + 5.11)) * Math.PI / 180.0);
        }

        // Видимость: высота > 0 и яркость < 6.0 (человеческий глаз)
        bool isVisible = altitude > 0 && star.Brightness < 6.0;

        return (altitude, azimuth, isVisible);
    }

    private static double CalculateLocalSiderealTime(DateTime localDateTime, double longitude)
    {
        DateTime utc = localDateTime.ToUniversalTime();
        double jd = JulianDate(utc);
        double T = (jd - 2451545.0) / 36525.0;
        double GMST = 280.46061837 + 360.98564736629 * (jd - 2451545.0) +
                      0.000387933 * T * T - T * T * T / 38710000.0;
        GMST = GMST % 360.0;
        if (GMST < 0) GMST += 360.0;
        
        double LST = GMST + longitude;
        LST = LST % 360.0;
        if (LST < 0) LST += 360.0;

        return LST / 15.0;
    }

    private static double JulianDate(DateTime utcDateTime)
    {
        int year = utcDateTime.Year;
        int month = utcDateTime.Month;
        double day = utcDateTime.Day + utcDateTime.Hour / 24.0 + utcDateTime.Minute / 1440.0 + utcDateTime.Second / 86400.0;

        if (month <= 2)
        {
            year -= 1;
            month += 12;
        }

        double A = Math.Floor((double)year / 100);
        double B = 2 - A + Math.Floor(A / 4);

        return Math.Floor(365.25 * (year + 4716)) + Math.Floor(30.6001 * (month + 1)) + day + B - 1524.5;
    }

    private static double ParseRightAscension(string raStr)
    {
        // Парсинг: "07h45m18.9s"
        if (string.IsNullOrWhiteSpace(raStr)) return 0;
        
        var parts = raStr.Split(new[] { 'h', 'm', 's' }, StringSplitOptions.RemoveEmptyEntries);
        double h = 0, m = 0, s = 0;

        if (parts.Length > 0) double.TryParse(parts[0], NumberStyles.Any, CultureInfo.InvariantCulture, out h);
        if (parts.Length > 1) double.TryParse(parts[1], NumberStyles.Any, CultureInfo.InvariantCulture, out m);
        if (parts.Length > 2) double.TryParse(parts[2], NumberStyles.Any, CultureInfo.InvariantCulture, out s);

        return h + m / 60.0 + s / 3600.0;
    }

    private static double ParseDeclination(string decStr)
    {
        // Парсинг: "+28°01'34""
        if (string.IsNullOrWhiteSpace(decStr)) return 0;

        // Убираем символы, оставляем числа
        decStr = decStr.Replace("°", " ").Replace("'", " ").Replace("\"", " ");
        var parts = decStr.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        double sign = decStr.Contains("-") ? -1 : 1;
        double d = 0, m = 0, s = 0;

        if (parts.Length > 0) double.TryParse(parts[0], NumberStyles.Any, CultureInfo.InvariantCulture, out d);
        if (parts.Length > 1) double.TryParse(parts[1], NumberStyles.Any, CultureInfo.InvariantCulture, out m);
        if (parts.Length > 2) double.TryParse(parts[2], NumberStyles.Any, CultureInfo.InvariantCulture, out s);

        double result = Math.Abs(d) + m / 60.0 + s / 3600.0;
        return sign * result * Math.PI / 180.0;
    }
}