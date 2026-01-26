using TransfereDot.Domain.Exceptions;
using TransfereDot.Domain.Helpers;

namespace TransfereDot.Domain.ValueObjects;

public sealed class Endereco : ValueObject
{
    private Endereco(
        string logradouro,
        string numero,
        string? complemento,
        string bairro,
        string cidade,
        string estado,
        string cep
    )
    {
        Factory.Validar(this);

        Logradouro = logradouro;
        Numero = numero;
        Complemento = complemento;
        Bairro = bairro;
        Cidade = cidade;
        Estado = estado;
        Cep = cep;
    }

    public string Logradouro { get; private set; } = null!;
    public string Numero { get; private set; } = null!;
    public string? Complemento { get; private set; }
    public string Bairro { get; private set; } = null!;
    public string Cidade { get; private set; } = null!;
    public string Estado { get; private set; } = null!;
    public string Cep { get; private set; } = null!;

    protected override IEnumerable<object> ObterValoresAtomicos()
    {
        yield return Logradouro;
        yield return Numero;
#pragma warning disable CS8603 // Possible null reference return.
        yield return Complemento;
#pragma warning restore CS8603 // Possible null reference return.
        yield return Bairro;
        yield return Cidade;
        yield return Estado;
        yield return Cep;
    }

    public static class Factory
    {
        public static Endereco Criar(
            string logradouro,
            string numero,
            string? complemento,
            string bairro,
            string cidade,
            string estado,
            string cep
        ) => new(logradouro, numero, complemento, bairro, cidade, estado, cep);

        public static bool Validar(Endereco endereco)
        {
            var erros = new List<string>();

            erros.AddRange(
                UtilidadesHelper.ValidarPropriedadeTipoString(
                    endereco.Logradouro,
                    nameof(endereco.Logradouro),
                    100
                )
            );
            erros.AddRange(
                UtilidadesHelper.ValidarPropriedadeTipoString(
                    endereco.Numero,
                    nameof(endereco.Numero),
                    10
                )
            );
            erros.AddRange(
                UtilidadesHelper.ValidarPropriedadeTipoString(
                    endereco.Bairro,
                    nameof(endereco.Bairro),
                    50
                )
            );
            erros.AddRange(
                UtilidadesHelper.ValidarPropriedadeTipoString(
                    endereco.Cidade,
                    nameof(endereco.Cidade),
                    50
                )
            );
            erros.AddRange(
                UtilidadesHelper.ValidarPropriedadeTipoString(
                    endereco.Estado,
                    nameof(endereco.Estado),
                    2
                )
            );
            erros.AddRange(
                UtilidadesHelper.ValidarPropriedadeTipoString(
                    endereco.Cep,
                    nameof(endereco.Cep),
                    8,
                    @"^\d{8}$"
                )
            );
            erros.AddRange(
                UtilidadesHelper.ValidarPropriedadeTipoString(
                    endereco.Complemento,
                    nameof(endereco.Complemento),
                    50
                )
            );

            if (erros.Count > 0)
                throw new ParametrosInvalidosException(
                    "O endereço possui propriedades inválidas: " + string.Join("; ", erros)
                );

            return true;
        }
    }
}
