using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using TransfereDot.Application.DTOs.Requests;
using TransfereDot.Application.DTOs.Responses;
using TransfereDot.Application.Interfaces;

namespace TransfereDot.Presentation.Controllers;

[ApiVersion(1)]
[ApiExplorerSettings(GroupName = "Carteira")]
[Route("api/v{version:apiVersion}/carteira")]
public sealed class CarteiraController : ApiBaseController
{
    [HttpGet("credito/{carteiraId:guid}")]
    public async Task<IActionResult> ObterCreditoCarteira(
        [FromRoute] Guid carteiraId,
        [FromServices] ICreditoUsuarioUseCase creditoCarteiraUseCase
    ) => FromResult(await creditoCarteiraUseCase.ObterCreditoCarteiraAsync(carteiraId));

    [HttpPost("adicionar-saldo/{carteiraId:guid}")]
    public async Task<IActionResult> AdicionarSaldo(
        [FromRoute] Guid carteiraId,
        [FromBody] AdicionarSaldoRequestDTO request,
        [FromServices] IAdicionarSaldoCarteiraUseCase adicionarSaldoUseCase
    ) => FromResult(await adicionarSaldoUseCase.AdicionarSaldoAsync(carteiraId, request.valor));

    [HttpPost("saque/{carteiraId:guid}")]
    public async Task<IActionResult> Sacar(
        [FromRoute] Guid carteiraId,
        [FromBody] SaqueRequestDTO request,
        [FromServices] ISaqueCarteiraUseCase saqueCarteiraUseCase
    ) => FromResult(await saqueCarteiraUseCase.SacarAsync(carteiraId, request.valor));

    [HttpPost("transferir")]
    public async Task<IActionResult> Transferir(
        [FromBody] TransferenciaRequestDTO request,
        [FromServices] ITransferenciaUseCase transferenciaUseCase
    ) => FromResult(await transferenciaUseCase.TransferirAsync(request));

    [HttpGet("{carteiraId:guid}/transferencias")]
    public async Task<IActionResult> ListarTransferencias(
        [FromRoute] Guid carteiraId,
        [FromQuery] DateTimeOffset? inicio,
        [FromQuery] DateTimeOffset? fim,
        [FromServices] ITransferenciaUseCase transferenciaUseCase
    ) => FromResult(await transferenciaUseCase.ListarPorCarteiraAsync(carteiraId, inicio, fim));
}
