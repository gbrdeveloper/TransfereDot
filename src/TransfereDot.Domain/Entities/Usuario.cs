using TransfereDot.Domain.Exceptions;
using TransfereDot.Domain.ValueObjects;

namespace TransfereDot.Domain.Entities;

public sealed class Usuario : Entity
{
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private Usuario() { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    public Usuario(
        string nome,
        string sobreNome,
        string logradouro,
        string numero,
        string? complemento,
        string bairro,
        string cidade,
        string estado,
        string cep,
        string emailEndereco
    )
    {
        Validar(this);

        Nome = nome;
        SobreNome = sobreNome;
        Endereco = Endereco.Factory.Criar(
            logradouro,
            numero,
            complemento,
            bairro,
            cidade,
            estado,
            cep
        );
        Email = Email.Factory.Criar(emailEndereco);
    }

    public string Nome { get; private set; }
    public string SobreNome { get; private set; }
    public Endereco Endereco { get; private set; }
    public Email Email { get; private set; }
    public Carteira? Carteira { get; set; }
    public bool Ativo { get; set; }

    #region "Métodos da Classe"
    private static bool Validar(Usuario usuario)
    {
        try
        {
            var erros = new List<string>();
            erros.AddRange(ValidarPropriedadeTipoString(usuario.Nome, nameof(Nome), 100));
            erros.AddRange(ValidarPropriedadeTipoString(usuario.SobreNome, nameof(SobreNome), 100));

            if (erros.Count > 0)
                throw new ParametrosInvalidosException(
                    "O usuário possui propriedades inválidas: " + string.Join("; ", erros)
                );
        }
        catch
        {
            throw;
        }

        return true;
    }
    #endregion


    #region "Factory da Classe"
    public static class Factory
    {
        public static Usuario Criar(
            string nome,
            string sobreNome,
            string logradouro,
            string numero,
            string? complemento,
            string bairro,
            string cidade,
            string estado,
            string cep,
            string emailEndereco
        ) =>
            new(
                nome,
                sobreNome,
                logradouro,
                numero,
                complemento,
                bairro,
                cidade,
                estado,
                cep,
                emailEndereco
            );
    }
    #endregion
}
