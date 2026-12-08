using kodekback.Application.Dtos.Auth;
using kodekback.Extensions;
using kodekback.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace kodekback.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("inscription")]
    public async Task<IActionResult> Inscription(InscriptionDto dto)
    {
        var reponse = await _authService.InscrireAsync(dto);
        return Ok(reponse);
    }

    [HttpPost("connexion")]
    public async Task<IActionResult> Connexion(ConnexionDto dto)
    {
        var reponse = await _authService.ConnexionAsync(dto);
        return Ok(reponse);
    }

    [Authorize]
    [HttpGet("moi")]
    public IActionResult GetMoi()
    {
        return Ok(new { id = User.GetUtilisateurId() });
    }
}