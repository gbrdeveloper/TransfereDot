using TransfereDot.Domain.Enums;
using TransfereDot.Domain.Exceptions;
using TransfereDot.Domain.ValueObjects;

namespace TransfereDot.Domain.Entities;

public sealed class Transferencia : Entity
{
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private Transferencia() { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    private Transferencia(
        decimal valor,
        string moeda,
        Guid contaOrigemId,
        Guid? contaDestinoId = null,
        string? descricao = null
    )
    {
        Dinheiro = Dinheiro.Factory.Criar(valor, moeda);
        ContaOrigemId = contaOrigemId;
        ContaDestinoId = contaDestinoId;
        Descricao = descricao;
        DataTransacao = DateTimeOffset.UtcNow;
        Cancelada = false;

        Validar(this);
    }

    public Dinheiro Dinheiro { get; private set; }
    public Guid ContaOrigemId { get; private set; }
    public Guid? ContaDestinoId { get; private set; }
    public string? Descricao { get; private set; }
    public DateTimeOffset DataTransacao { get; private set; }
    public bool Cancelada { get; private set; }
    public EnTipoTransferencia Tipo { get; private set; }

    #region "Métodos da Classe"

    public void RealizarTransferenciaEntreContas(Carteira carteiraOrigem, Carteira carteiraDestino)
    {
        if (carteiraOrigem.Dinheiro.Saldo < Dinheiro.Saldo)
            throw new ParametrosInvalidosException("Saldo insuficiente na carteira de origem.");

        if (string.IsNullOrWhiteSpace(carteiraOrigem.Dinheiro.Moeda))
            throw new ParametrosInvalidosException("A moeda da carteira de origem é inválida.");

        if (carteiraOrigem.Dinheiro.Moeda != carteiraDestino.Dinheiro.Moeda)
            throw new ParametrosInvalidosException(
                "As moedas das carteiras devem ser iguais para realizar a transferência."
            );

        carteiraOrigem.Debitar(Dinheiro);
        carteiraDestino.Creditar(Dinheiro);

        ContaOrigemId = carteiraOrigem.UsuarioId;
        ContaDestinoId = carteiraDestino.UsuarioId;
        Tipo = EnTipoTransferencia.EntreContas;
    }

    public void RegistrarTransferenciaDeposito(Carteira carteira)
    {
        carteira.Creditar(Dinheiro);
        ContaDestinoId = carteira.UsuarioId;
        Tipo = EnTipoTransferencia.Deposito;
    }

    public void RegistrarTransferenciaSaque(Carteira carteira)
    {
        if (carteira.Dinheiro.Saldo < Dinheiro.Saldo)
            throw new ParametrosInvalidosException("Saldo insuficiente na carteira.");

        carteira.Debitar(Dinheiro);
        ContaOrigemId = carteira.UsuarioId;
        Tipo = EnTipoTransferencia.Saque;
    }

    public void CancelarTransferenciaEntreContas(Carteira carteiraOrigem, Carteira carteiraDestino)
    {
        if (Cancelada)
            throw new ParametrosInvalidosException("A transferência já foi cancelada.");

        carteiraDestino.Debitar(Dinheiro);
        carteiraOrigem.Creditar(Dinheiro);
        Cancelar();
    }

    public void Cancelar() => Cancelada = true;

    private static bool Validar(Transferencia transferencia)
    {
        var erros = new List<string>();

        if (transferencia.Dinheiro.Saldo <= 0)
            erros.Add("O valor da transferência deve ser maior que zero.");

        if (string.IsNullOrWhiteSpace(transferencia.Dinheiro.Moeda))
            erros.Add("A moeda da transferência é obrigatória.");

        if (
            transferencia.ContaOrigemId == Guid.Empty
            || Guid.TryParseExact(transferencia.ContaOrigemId.ToString(), "D", out _) == false
        )
            erros.Add("A conta de origem é inválida.");

        if (
            transferencia.ContaDestinoId == Guid.Empty
            || Guid.TryParseExact(transferencia.ContaDestinoId.ToString(), "D", out _) == false
        )
            erros.Add("A conta de destino é inválida.");

        if (erros.Count > 0)
            throw new ParametrosInvalidosException(string.Join(" ", erros));

        return true;
    }
    #endregion

    #region  "Factory da Classe"
    public static class Factory
    {
        public static Transferencia Criar(
            decimal valor,
            string moeda,
            Guid contaOrigemId,
            Guid contaDestinoId,
            string? descricao
        ) => new(valor, moeda, contaOrigemId, contaDestinoId, descricao);
    }
    #endregion
}
