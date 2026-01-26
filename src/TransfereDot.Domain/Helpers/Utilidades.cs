using System.Text.RegularExpressions;

namespace TransfereDot.Domain.Helpers;

public static class UtilidadesHelper
{
    public static IReadOnlyList<string> ValidarPropriedadeTipoString(
        string? valor,
        string nomePropriedade,
        int? tamanhoMaximo = null,
        string? validacaoRegex = null
    )
    {
        var erros = new List<string>();

        if (string.IsNullOrWhiteSpace(valor))
            erros.Add($"O campo '{nomePropriedade}' é obrigatório.");

        if (valor is not null && tamanhoMaximo.HasValue && valor.Length > tamanhoMaximo.Value)
            erros.Add(
                $"O campo '{nomePropriedade}' excede o tamanho máximo permitido de {tamanhoMaximo.Value} caracteres."
            );

        if (valor is not null && validacaoRegex is not null)
        {
            var regex = new Regex(validacaoRegex);

            if (!regex.IsMatch(valor))
                erros.Add($"O campo '{nomePropriedade}' possui um formato inválido.");
        }

        return erros.AsReadOnly();
    }
}
