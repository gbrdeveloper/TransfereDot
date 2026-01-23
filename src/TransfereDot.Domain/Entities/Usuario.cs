using TransfereDot.Domain.ValueObjects;

namespace TransfereDot.Domain.Entities;

public sealed class Usuario(string nome, string sobreNome, Endereco endereco, Email email) : Entity
{
    public string Nome { get; private set; } = nome;
    public string SobreNome { get; private set; } = sobreNome;
    public Endereco Endereco { get; set; } = endereco;
    public Email Email { get; private set; } = email;
    public DateTimeOffset CriadoAs { get; private set; } = DateTimeOffset.UtcNow;
}
