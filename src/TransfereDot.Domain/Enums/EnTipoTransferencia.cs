using System.ComponentModel;

namespace TransfereDot.Domain.Enums;

public enum EnTipoTransferencia
{
    [Description("Transferência entre contas")]
    EntreContas = 1,

    [Description("Depósito")]
    Deposito = 2,

    [Description("Saque")]
    Saque = 3,
}
