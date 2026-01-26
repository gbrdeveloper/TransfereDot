namespace TransfereDot.Domain.Entities;

public abstract class Entity
{
    protected Entity()
    {
        Id = Guid.CreateVersion7();
        CriadoEm = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }
    public DateTimeOffset CriadoEm { get; private set; }
}
