namespace App.Notes.Application.Services.Auth
{
    public interface IJwtTokenService
    {
        string CreateAccessToken(Guid userId, string email);
    }
}
 