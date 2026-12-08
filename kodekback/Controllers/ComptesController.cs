using kodekback.Application.Dtos.Comptes;
using kodekback.Extensions;
using kodekback.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace kodekback.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ComptesController : ControllerBase
{
    private readonly ICompteService _compteService;

    public ComptesController(ICompteService compteService)
    {
        _compteService = compteService;
    }

    [HttpGet]
    public async Task<IActionResult> Lister()
    {
        var reponse = await _compteService.ListerAsync(User.GetUtilisateurId());
        return Ok(reponse);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtenir(int id)
    {
        var reponse = await _compteService.ObtenirAsync(id, User.GetUtilisateurId());
        return Ok(reponse);
    }

    [HttpPost]
    public async Task<IActionResult> Creer(CompteRequeteDto dto)
    {
        var reponse = await _compteService.CreerAsync(dto, User.GetUtilisateurId());
        return CreatedAtAction(nameof(Obtenir), new { id = reponse.Id }, reponse);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Modifier(int id, CompteRequeteDto dto)
    {
        var reponse = await _compteService.ModifierAsync(id, dto, User.GetUtilisateurId());
        return Ok(reponse);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Supprimer(int id)
    {
        await _compteService.SupprimerAsync(id, User.GetUtilisateurId());
        return NoContent();
    }
}