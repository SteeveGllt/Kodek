using kodekback.Dtos.Enveloppes;
using kodekback.Extensions;
using kodekback.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace kodekback.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EnveloppesController : ControllerBase
{
    private readonly IEnveloppeService _enveloppeService;

    public EnveloppesController(IEnveloppeService enveloppeService)
    {
        _enveloppeService = enveloppeService;
    }

    [HttpGet]
    public async Task<IActionResult> Lister()
    {
        var reponse = await _enveloppeService.ListerAsync(User.GetUtilisateurId());
        return Ok(reponse);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtenir(int id)
    {
        var reponse = await _enveloppeService.ObtenirAsync(id, User.GetUtilisateurId());
        return Ok(reponse);
    }

    [HttpPost]
    public async Task<IActionResult> Creer(EnveloppeRequeteDto dto)
    {
        var reponse = await _enveloppeService.CreerAsync(dto, User.GetUtilisateurId());
        return CreatedAtAction(nameof(Obtenir), new { id = reponse.Id }, reponse);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Modifier(int id, EnveloppeRequeteDto dto)
    {
        var reponse = await _enveloppeService.ModifierAsync(id, dto, User.GetUtilisateurId());
        return Ok(reponse);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Supprimer(int id)
    {
        await _enveloppeService.SupprimerAsync(id, User.GetUtilisateurId());
        return NoContent();
    }
}