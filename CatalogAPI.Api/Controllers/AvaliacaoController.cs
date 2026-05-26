using CatalogAPI.Domain.DTOs;
using CatalogAPI.Domain.Entities;
using CatalogAPI.Domain.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CatalogAPI.Api.Controllers
{
    public class AvaliacaoController : BaseController
    {
        private readonly IAvaliacaoService _service;

        public AvaliacaoController(IHttpContextAccessor httpContextAccessor,
                                   IAvaliacaoService avaliacaoService,
                                   InfoToken infoToken) : base(httpContextAccessor, infoToken)
        {
            _service = avaliacaoService;
        }

        [HttpGet("/api/jogos/{jogoId}/avaliacoes")]
        public async Task<IActionResult> GetByJogo(int jogoId)
        {
            var avaliacoes = await _service.GetByJogoIdAsync(jogoId);
            return Ok(avaliacoes);
        }

        [HttpPost("/api/jogos/{jogoId}/avaliacoes")]
        public async Task<IActionResult> Create(int jogoId, [FromBody] Avaliacao avaliacao)
        {
            avaliacao.JogoId = jogoId;
            avaliacao.UsuarioId = _infoToken.Id;
            await _service.CreateAsync(avaliacao);
            return Ok();
        }

        [HttpDelete("/api/avaliacoes/{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await _service.DeleteAsync(id);
            return Ok();
        }
    }
}
