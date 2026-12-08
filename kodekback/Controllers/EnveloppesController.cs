using kodekback.Application.Dtos.Enveloppes;
using kodekback.Extensions;
using kodekback.Application.Services;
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
    public async Task<IActionResult> Lister([FromQuery] bool archivees = false)
    {
        var reponse = await _enveloppeService.ListerAsync(archivees, User.GetUtilisateurId());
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

    [HttpPut("{id:int}/archivage")]
    public async Task<IActionResult> Archiver(int id)
    {
        var reponse = await _enveloppeService.ArchiverAsync(id, User.GetUtilisateurId());
        return Ok(reponse);
    }

    [HttpPut("{id:int}/desarchivage")]
    public async Task<IActionResult> Desarchiver(int id)
    {
        var reponse = await _enveloppeService.DesarchiverAsync(id, User.GetUtilisateurId());
        return Ok(reponse);
    }
}