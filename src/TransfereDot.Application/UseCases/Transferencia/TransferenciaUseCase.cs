using System.Net;
using Microsoft.Extensions.Logging;
using TransfereDot.Application.DTOs.Requests;
using TransfereDot.Application.DTOs.Responses;
using TransfereDot.Application.Extensions;
using TransfereDot.Application.Interfaces;
using TransfereDot.Domain.Interfaces.Repositories;
using TransfereDot.Shared.Results;

namespace TransfereDot.Application.UseCases.Transferencia;

public sealed class TransferenciaUseCase(
    ITransferenciaRepository transferenciaRepository,
    ICarteiraRepository carteiraRepository,
    ILogger<TransferenciaUseCase> logger
) : ITransferenciaUseCase
{
    private readonly ITransferenciaRepository _transferenciaRepository = transferenciaRepository;
    private readonly ICarteiraRepository _carteiraRepository = carteiraRepository;
    private readonly ILogger<TransferenciaUseCase> _logger = logger;

    public async Task<Result<TransferenciaResponseDTO>> TransferirAsync(
        TransferenciaRequestDTO request
    )
    {
        if (request == null)
        {
            _logger.LogWarning("Requisição de transferência inválida");
            return Result<TransferenciaResponseDTO>.RetornarFalha(
                new Failure(HttpStatusCode.BadRequest, "Requisição inválida.")
            );
        }

        _logger.LogInformation(
            "Iniciando transferência de {Origem} para {Destino} valor={Valor}",
            request.contaOrigemId,
            request.contaDestinoId,
            request.valor
        );

        var origem = await _carteiraRepository.ObterPorIdAsync(request.contaOrigemId);
        var destino = await _carteiraRepository.ObterPorIdAsync(request.contaDestinoId);

        if (origem is null || destino is null)
            return Result<TransferenciaResponseDTO>.RetornarFalha(
                new Failure(
                    HttpStatusCode.NotFound,
                    "Carteira de origem ou destino não encontrada."
                )
            );

        var novaTransferencia = Domain.Entities.Transferencia.Factory.Criar(
            request.valor,
            origem.Dinheiro.Moeda,
            origem.UsuarioId,
            destino.UsuarioId,
            request.descricao
        );

        novaTransferencia.RealizarTransferenciaEntreContas(origem, destino);

        try
        {
            await _carteiraRepository.AplicarTransferenciaAsync(novaTransferencia, origem, destino);
            _logger.LogInformation(
                "Transferência {TransferId} concluída de {Origem} para {Destino}",
                novaTransferencia.Id,
                novaTransferencia.ContaOrigemId,
                novaTransferencia.ContaDestinoId
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Erro ao aplicar transferência {TransferId}",
                novaTransferencia.Id
            );
            throw;
        }

        return Result<TransferenciaResponseDTO>.RetornarSucesso(
            new(
                novaTransferencia.Id,
                novaTransferencia.Dinheiro.Saldo,
                novaTransferencia.Dinheiro.Moeda,
                novaTransferencia.DataTransacao,
                novaTransferencia.Descricao
            ),
            HttpStatusCode.Created,
            "Transferência realizada com sucesso."
        );
    }

    public async Task<Result<IEnumerable<TransferenciaListItemDTO>>> ListarPorCarteiraAsync(
        Guid carteiraId,
        DateTimeOffset? inicio,
        DateTimeOffset? fim
    )
    {
        if (carteiraId == Guid.Empty)
            return Result<IEnumerable<TransferenciaListItemDTO>>.RetornarFalha(
                new Failure(HttpStatusCode.BadRequest, "ID da carteira inválido.")
            );

        var transferencias = await _transferenciaRepository.ListarPorCarteiraAsync(
            carteiraId,
            inicio,
            fim
        );

        var lista = transferencias.Select(t => new TransferenciaListItemDTO(
            t.Id,
            t.Dinheiro.Saldo,
            t.Dinheiro.Moeda,
            t.ContaOrigemId,
            t.ContaDestinoId,
            t.DataTransacao,
            t.Descricao,
            t.Cancelada,
            t.Tipo.ObterDescricao()
        ));

        return Result<IEnumerable<TransferenciaListItemDTO>>.RetornarSucesso(lista);
    }
}
