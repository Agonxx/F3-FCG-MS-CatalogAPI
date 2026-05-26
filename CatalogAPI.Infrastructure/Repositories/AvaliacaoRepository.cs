using CatalogAPI.Domain.Entities;
using CatalogAPI.Domain.Interfaces.Repositories;
using MongoDB.Driver;

namespace CatalogAPI.Infrastructure.Repositories
{
    public class AvaliacaoRepository : IAvaliacaoRepository
    {
        private readonly IMongoCollection<Avaliacao> _collection;

        public AvaliacaoRepository(IMongoDatabase database)
        {
            _collection = database.GetCollection<Avaliacao>("avaliacoes");
        }

        public async Task<List<Avaliacao>> GetByJogoIdAsync(int jogoId)
        {
            return await _collection.Find(a => a.JogoId == jogoId).ToListAsync();
        }

        public async Task CreateAsync(Avaliacao avaliacao)
        {
            await _collection.InsertOneAsync(avaliacao);
        }

        public async Task DeleteAsync(string id)
        {
            await _collection.DeleteOneAsync(a => a.Id == id);
        }
    }
}
