namespace CAMPUS.DOMAIN.Repositories;

/// <summary>One bar or slice in a dashboard chart, for example "Eindhoven" with 4 requests.</summary>
public class ChartPoint
{
    public string Label { get; set; } = string.Empty;
    public int Count { get; set; }
}
