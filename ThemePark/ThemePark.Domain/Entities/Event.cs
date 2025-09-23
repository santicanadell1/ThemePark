namespace ThemePark.Entities;

public class Event
{
    private Guid _id;

    public Guid Id
    {
        get => _id;
        set
        {
            if (value == Guid.Empty)
            {
                throw new ArgumentException("El Id no puede ser un Guid vacío", nameof(Id));
            }

            _id = value;
        }
    }
}