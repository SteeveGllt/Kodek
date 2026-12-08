using kodekback.Application.Dtos.Budgets;
using kodekback.Extensions;
using kodekback.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace kodekback.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class BudgetsController : ControllerBase
{
    private readonly IBudgetService _budgetService;

    public BudgetsController(IBudgetService budgetService)
    {
        _budgetService = budgetService;
    }

    [HttpGet("{annee:int}/{mois:int}")]
    public async Task<IActionResult> ObtenirParMois(int annee, int mois)
    {
        var reponse = await _budgetService.ObtenirParMoisAsync(annee, mois, User.GetUtilisateurId());
        return Ok(reponse);
    }

    [HttpPost]
    public async Task<IActionResult> Creer(BudgetCreationDto dto)
    {
        var reponse = await _budgetService.CreerAsync(dto, User.GetUtilisateurId());
        return CreatedAtAction(nameof(ObtenirParMois), new { annee = reponse.Annee, mois = reponse.Mois }, reponse);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Modifier(int id, BudgetModificationDto dto)
    {
        var reponse = await _budgetService.ModifierAsync(id, dto, User.GetUtilisateurId());
        return Ok(reponse);
    }

    [HttpPut("{budgetId:int}/allocations/{enveloppeId:int}")]
    public async Task<IActionResult> DefinirAllocation(int budgetId, int enveloppeId, AllocationRequeteDto dto)
    {
        var reponse = await _budgetService.DefinirAllocationAsync(budgetId, enveloppeId, dto, User.GetUtilisateurId());
        return Ok(reponse);
    }
}