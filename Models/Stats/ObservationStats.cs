namespace AstroDB.Models.Stats;

using System.Collections.Generic;

public sealed record ObservationStats(
    int Total,
    int Observed,
    int Planned,
    double ObservedPercent,
    IReadOnlyList<StatRow> TopConstellations,
    IReadOnlyList<StatRow> TopTypes,
    IReadOnlyList<StatRow> AltitudeDistribution
);