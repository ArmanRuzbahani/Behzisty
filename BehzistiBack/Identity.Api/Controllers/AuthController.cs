using Identity.Api.DTO;
using Identity.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Api.Controllers;


    [ApiController]
    [Route("api/v1/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthRepository _authRepository;
        private readonly IConfiguration _config;

    public AuthController(IAuthRepository authRepository, IConfiguration config)
    {
         _authRepository = authRepository;
        _config = config;
    }

    [HttpPost("register/Real")]
    public async Task<IActionResult> RegisterReal([FromBody] RealDonorDto dto, CancellationToken ct)
    {
        var ok = await _authRepository.RegisterRealDonorAsync(dto, ct);
        return Ok(new { success = ok });
    }
    [HttpPost("register/Legal")]
    public async Task<IActionResult> RegisterLegal([FromBody] LegalDonorDto dto, CancellationToken ct)
    {
        var ok = await _authRepository.RegisterLegalDonorAsync(dto, ct);
        return Ok(new { success = ok });

    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto, CancellationToken ct)
    {
        var result = await _authRepository.LoginAsync(dto, ct);
        if (result == null)
            return Unauthorized(new { message = "Invalid credentials or not registered." });

        return Ok(result);

    }

    [HttpPost("refresh")] 
    public async Task<IActionResult> Refresh([FromBody] RefreshDto dto, CancellationToken ct)
    {
        var result = await _authRepository.RefreshAsync(dto, ct);
        if(result is null)
           return Unauthorized(new { message = "Refresh token invalid or expired." });

        return Ok(result);

    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] RefreshDto dto, CancellationToken ct)
    {
        await _authRepository.LogoutAsync(dto, ct);
        return Ok(new { success = true });
    }

    [HttpGet("sso-login")]
    public IActionResult SsoLogin()
    {
        var baseUrl = _config["Sso:BaseUrl"];
        var clientId = _config["Sso:ClientId"];
        var redirectUri = Uri.EscapeDataString(_config["Sso:RedirectUri"]);
        var state = Guid.NewGuid().ToString("N");

        HttpContext.Session.SetString("sso_state", state);

        var url = $"{baseUrl}/connect/authorize" +
                  $"?response_type=code&scope=openid profile" +
                  $"&client_id={clientId}&state={state}" +
                  $"&redirect_uri={redirectUri}";

        return Redirect(url);
    }

    //بعد از تایید هویت SSO بازگشت
    [HttpGet("sso-callback")]
    public async Task<IActionResult> SsoCallback(
        [FromQuery] string code, [FromQuery] string state)
    {
        var savedState = HttpContext.Session.GetString("sso_state");
        if (savedState != state)
            return BadRequest("invalid state");

        var result = await _authRepository.SSOLoginAsync(code);
        if (result == null)
            return Unauthorized();

        return Ok(result);
    }
}
