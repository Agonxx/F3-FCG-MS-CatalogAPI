using CatalogAPI.Domain.Entities;

namespace CatalogAPI.Domain.Interfaces.Services
{
    public interface IAvaliacaoService
    {
        Task<List<Avaliacao>> GetByJogoIdAsync(int jogoId);
        Task CreateAsync(Avaliacao avaliacao);
        Task DeleteAsync(string id);
    }
}
