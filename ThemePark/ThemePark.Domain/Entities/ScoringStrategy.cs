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

    private string _description = string.Empty;

    public string Description
    {
        get => _description;
        set
        {
            if (value == string.Empty)
            {
                throw new ArgumentException();
            }

            _description = value;
        }
    }

    public string Configuration { get; set; } = string.Empty;

    public ScoringStrategy()
    {
    }
}
