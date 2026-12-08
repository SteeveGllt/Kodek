using kodekback.Application.Dtos.Transferts;
using kodekback.Extensions;
using kodekback.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace kodekback.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class TransfertsController : ControllerBase
{
    private readonly ITransfertService _transfertService;

    public TransfertsController(ITransfertService transfertService)
    {
        _transfertService = transfertService;
    }

    [HttpGet("{annee:int}/{mois:int}")]
    public async Task<IActionResult> Lister(int annee, int mois)
    {
        var reponse = await _transfertService.ListerAsync(annee, mois, User.GetUtilisateurId());
        return Ok(reponse);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtenir(int id)
    {
        var reponse = await _transfertService.ObtenirAsync(id, User.GetUtilisateurId());
        return Ok(reponse);
    }

    [HttpPost]
    public async Task<IActionResult> Creer(TransfertRequeteDto dto)
    {
        var reponse = await _transfertService.CreerAsync(dto, User.GetUtilisateurId());
        return CreatedAtAction(nameof(Obtenir), new { id = reponse.Id }, reponse);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Modifier(int id, TransfertRequeteDto dto)
    {
        var reponse = await _transfertService.ModifierAsync(id, dto, User.GetUtilisateurId());
        return Ok(reponse);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Supprimer(int id)
    {
        await _transfertService.SupprimerAsync(id, User.GetUtilisateurId());
        return NoContent();
    }
}