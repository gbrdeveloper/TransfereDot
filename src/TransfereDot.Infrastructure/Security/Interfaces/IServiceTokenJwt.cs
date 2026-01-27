namespace TransfereDot.Infrastructure.Security.Interfaces;

using TransfereDot.Infrastructure.Security.Models;

public interface IServiceTokenJwt
{
    Token GerarTokenJwt(string email);
}
