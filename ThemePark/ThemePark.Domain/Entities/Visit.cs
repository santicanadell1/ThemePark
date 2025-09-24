namespace ThemePark.Entities;

public class Visit
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string AttractionName { get; private set; }
    public Attraction? Attraction { get; private set; }
    public DateTime EntryTime { get; private set; }
    public DateTime? ExitTime { get; private set; }
    public bool IsActive { get; private set; }

    public Visit(Guid userId, string attractionName, DateTime entryTime)
    {
        if(userId == Guid.Empty)
        {
            throw new ArgumentException("UserId no puede ser vacío", nameof(userId));
        }

        if(string.IsNullOrWhiteSpace(attractionName))
        {
            throw new ArgumentException("AttractionName no puede ser vacío", nameof(attractionName));
        }

        Id = Guid.NewGuid();
        UserId = userId;
        AttractionName = attractionName;
        Attraction = null;
        EntryTime = entryTime;
        ExitTime = null;
        IsActive = true;
    }

    public Visit(Guid userId, Attraction attraction, DateTime entryTime)
    {
        if(userId == Guid.Empty)
        {
            throw new ArgumentException("UserId no puede ser vacío", nameof(userId));
        }

        if(attraction == null)
        {
            throw new ArgumentException("Attraction no puede ser null", nameof(attraction));
        }

        Id = Guid.NewGuid();
        UserId = userId;
        AttractionName = attraction.Nombre;
        Attraction = attraction;
        EntryTime = entryTime;
        ExitTime = null;
        IsActive = true;
    }

    public void MarkExit(DateTime exitTime)
    {
        ExitTime = exitTime;
        IsActive = false;
    }
}
