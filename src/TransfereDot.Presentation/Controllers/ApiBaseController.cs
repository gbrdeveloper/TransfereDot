using Microsoft.AspNetCore.Mvc;
using TransfereDot.Shared.Results;

namespace TransfereDot.Presentation.Controllers;

[ApiController]
public abstract class ApiBaseController : ControllerBase
{
    protected IActionResult FromResult<T>(Result<T> resultado)
    {
        if (resultado.EhSucesso)
        {
            var apiResponse = new ApiResponse<T>(
                sucesso: true,
                mensagem: resultado.Mensagem,
                dados: resultado.Sucesso!,
                erros: null
            );

            return StatusCode((int)resultado.CodigoHttp, apiResponse);
        }
        else
        {
            var retorno = resultado.Falha!;
            var apiResponse = new ApiResponse<T>(
                sucesso: false,
                mensagem: retorno.mensagem,
                dados: default,
                erros: [retorno.mensagem]
            );

            return StatusCode((int)resultado.CodigoHttp, apiResponse);
        }
    }
}
