using ThemePark.Entities;

namespace ThemePark.Models.Attractions;

public class VisitResponseModel
{
    public string Id { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string AttractionName { get; set; } = string.Empty;
    public string EntryTime { get; set; } = string.Empty;
    public string? ExitTime { get; set; }
    public bool IsActive { get; set; }

    public static VisitResponseModel FromVisit(Visit visit)
    {
        return new VisitResponseModel
        {
            Id = visit.Id.ToString(),
            UserId = visit.UserId.ToString(),
            AttractionName = visit.AttractionName,
            EntryTime = visit.EntryTime.ToString("yyyy-MM-ddTHH:mm:ss"),
            ExitTime = visit.ExitTime?.ToString("yyyy-MM-ddTHH:mm:ss"),
            IsActive = visit.IsActive
        };
    }
}
