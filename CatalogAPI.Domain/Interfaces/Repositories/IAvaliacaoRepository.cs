using CatalogAPI.Domain.Entities;

namespace CatalogAPI.Domain.Interfaces.Repositories
{
    public interface IAvaliacaoRepository
    {
        Task<List<Avaliacao>> GetByJogoIdAsync(int jogoId);
        Task CreateAsync(Avaliacao avaliacao);
        Task DeleteAsync(string id);
    }
}
