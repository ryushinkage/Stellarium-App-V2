using System;
using System.Linq;
using System.Threading.Tasks;
using AstroDB.Models;
using AstroDB.Models.Stats;

namespace AstroDB.Services;

public sealed class StatisticsService
{
    private readonly DatabaseService _db;

    public StatisticsService(DatabaseService db)
    {
        _db = db;
    }

    public async Task<ObservationStats> BuildWishlistStatsAsync()
    {
        var wishlist = await _db.GetWishlistAsync();

        var total = wishlist.Count;
        var observed = wishlist.Count(x => x.IsObserved);
        var planned = total - observed;

        var percent = total == 0 ? 0 : (double)observed / total * 100.0;

        var topConstellations = wishlist
            .Where(x => x.AstroObject?.Constellation != null)
            .GroupBy(x => x.AstroObject!.Constellation!.Name)
            .Select(g => new StatRow(g.Key, g.Count()))
            .OrderByDescending(x => x.Count)
            .Take(10)
            .ToList();

        var topTypes = wishlist
            .Where(x => x.AstroObject != null)
            .GroupBy(x => x.AstroObject!.ObjectType?.Name ?? "Невідомий тип")
            .Select(g => new StatRow(g.Key, g.Count()))
            .OrderByDescending(x => x.Count)
            .Take(10)
            .ToList();


        // Altitude distribution (как в Wishlist)
        var now = DateTime.Now;
        double lat = 50.45;
        double lon = 30.52;

        var altitudes = wishlist
            .Where(x => x.AstroObject != null)
            .Select(x =>
            {
                var pos = AstroCalculator.CalculatePosition(x.AstroObject!, lat, lon, now);
                return pos.altitude;
            })
            .ToList();

        var altitudeDistribution = new[]
        {
            new StatRow("< 0°",   altitudes.Count(a => a < 0)),
            new StatRow("0–20°",  altitudes.Count(a => a >= 0 && a < 20)),
            new StatRow("20–40°", altitudes.Count(a => a >= 20 && a < 40)),
            new StatRow("> 40°",  altitudes.Count(a => a >= 40)),
        };

        return new ObservationStats(
            Total: total,
            Observed: observed,
            Planned: planned,
            ObservedPercent: percent,
            TopConstellations: topConstellations,
            TopTypes: topTypes,
            AltitudeDistribution: altitudeDistribution
        );
    }
}
