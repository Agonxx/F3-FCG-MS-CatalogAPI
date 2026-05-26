using CatalogAPI.Domain.Entities;
using CatalogAPI.Domain.Interfaces.Repositories;
using CatalogAPI.Domain.Interfaces.Services;

namespace CatalogAPI.Application.Services
{
    public class AvaliacaoService : IAvaliacaoService
    {
        private readonly IAvaliacaoRepository _repo;

        public AvaliacaoService(IAvaliacaoRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Avaliacao>> GetByJogoIdAsync(int jogoId)
        {
            return await _repo.GetByJogoIdAsync(jogoId);
        }

        public async Task CreateAsync(Avaliacao avaliacao)
        {
            if (avaliacao.Nota < 1 || avaliacao.Nota > 5)
                throw new Exception("Nota deve ser entre 1 e 5");

            if (string.IsNullOrWhiteSpace(avaliacao.Comentario))
                throw new Exception("Comentário obrigatório");

            await _repo.CreateAsync(avaliacao);
        }

        public async Task DeleteAsync(string id)
        {
            await _repo.DeleteAsync(id);
        }
    }
}
