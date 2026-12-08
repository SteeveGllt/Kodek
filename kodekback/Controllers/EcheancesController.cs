using kodekback.Application.Dtos.Echeances;
using kodekback.Extensions;
using kodekback.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace kodekback.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class EcheancesController : ControllerBase
{
    private readonly IEcheanceService _echeanceService;

    public EcheancesController(IEcheanceService echeanceService)
    {
        _echeanceService = echeanceService;
    }

    [HttpGet]
    public async Task<IActionResult> Lister()
    {
        var reponse = await _echeanceService.ListerAsync(User.GetUtilisateurId());
        return Ok(reponse);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtenir(int id)
    {
        var reponse = await _echeanceService.ObtenirAsync(id, User.GetUtilisateurId());
        return Ok(reponse);
    }

    [HttpPost]
    public async Task<IActionResult> Creer(EcheanceRequeteDto dto)
    {
        var reponse = await _echeanceService.CreerAsync(dto, User.GetUtilisateurId());
        return CreatedAtAction(nameof(Obtenir), new { id = reponse.Id }, reponse);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Modifier(int id, EcheanceRequeteDto dto)
    {
        var reponse = await _echeanceService.ModifierAsync(id, dto, User.GetUtilisateurId());
        return Ok(reponse);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Supprimer(int id)
    {
        await _echeanceService.SupprimerAsync(id, User.GetUtilisateurId());
        return NoContent();
    }

    [HttpPost("{id:int}/prelevement")]
    public async Task<IActionResult> Prelever(int id, PrelevementRequeteDto dto)
    {
        var reponse = await _echeanceService.PreleverAsync(id, dto, User.GetUtilisateurId());
        return CreatedAtAction(nameof(DepensesController.Obtenir), "Depenses", new { id = reponse.Id }, reponse);
    }
}