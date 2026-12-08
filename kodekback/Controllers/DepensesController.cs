using kodekback.Application.Dtos.Depenses;
using kodekback.Extensions;
using kodekback.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace kodekback.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class DepensesController : ControllerBase
{
    private readonly IDepenseService _depenseService;

    public DepensesController(IDepenseService depenseService)
    {
        _depenseService = depenseService;
    }

    [HttpGet("{annee:int}/{mois:int}")]
    public async Task<IActionResult> Lister(int annee, int mois)
    {
        var reponse = await _depenseService.ListerAsync(annee, mois, User.GetUtilisateurId());
        return Ok(reponse);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtenir(int id)
    {
        var reponse = await _depenseService.ObtenirAsync(id, User.GetUtilisateurId());
        return Ok(reponse);
    }

    [HttpPost]
    public async Task<IActionResult> Creer(DepenseRequeteDto dto)
    {
        var reponse = await _depenseService.CreerAsync(dto, User.GetUtilisateurId());
        return CreatedAtAction(nameof(Obtenir), new { id = reponse.Id }, reponse);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Modifier(int id, DepenseRequeteDto dto)
    {
        var reponse = await _depenseService.ModifierAsync(id, dto, User.GetUtilisateurId());
        return Ok(reponse);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Supprimer(int id)
    {
        await _depenseService.SupprimerAsync(id, User.GetUtilisateurId());
        return NoContent();
    }
}