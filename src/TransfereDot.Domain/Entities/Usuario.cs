namespace TransfereDot.Domain.Entities;

public sealed class Usuario(string nome, string sobreNome) : Entity
{
    public string Nome { get; private set; } = nome;
    public string SobreNome { get; private set; } = sobreNome;
}
