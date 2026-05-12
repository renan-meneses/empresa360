namespace Empresa360.Domain.Interfaces;

public interface IAuthService
{
    Task<string> GenerateTokenAsync(Guid usuarioId, string email, Guid perfilId, Guid empresaId);
    string HashPassword(string password);
    bool VerifyPassword(string password, string hash);
}
