namespace ThemePark.Entities;

public class ScoringStrategy
{
    private string _name = string.Empty;

    public string Name
    {
        get => _name;
        set
        {
            if (value == string.Empty)
            {
                throw new ArgumentException();
            }

            _name = value;
        }
    }

    public string Description { get; set; } = string.Empty;

    public ScoringStrategy()
    {
    }
}
