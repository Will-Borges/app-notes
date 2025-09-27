using App.Notes.Application.Services.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace App.Notes.Controllers
{
    [ApiController]
    [Route("auth")]
    public class AuthController : ControllerBase
    {
        public record TokenRequest(string Email, Guid? UserId);
        public record TokenResponse(string AccessToken);


        [HttpPost("token")]
        [AllowAnonymous]
        public ActionResult<TokenResponse> CreateToken([FromServices] IJwtTokenService tokens, [FromBody] TokenRequest body)
        {
            var uid = body.UserId ?? Guid.NewGuid();
            var token = tokens.CreateAccessToken(uid, body.Email);
            return Ok(new TokenResponse(token));
        }
    }
}
