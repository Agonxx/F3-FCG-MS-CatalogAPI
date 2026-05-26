using CatalogAPI.Domain.Entities;
using CatalogAPI.Domain.Extensions;
using CatalogAPI.Domain.Interfaces.Repositories;
using CatalogAPI.Domain.Interfaces.Services;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace CatalogAPI.Application.Services
{
    public class JogoService : IJogoService
    {
        private readonly IJogoRepository _repo;
        private readonly IDistributedCache _cache;
        private const string CacheKey = "jogos:all";

        public JogoService(IJogoRepository repo, IDistributedCache cache)
        {
            _repo = repo;
            _cache = cache;
        }

        public async Task<Jogo> GetByIdAsync(int id)
        {
            var jogo = await _repo.GetById(id);

            if (jogo is null)
                throw new Exception("Jogo não encontrado");

            return jogo;
        }

        public async Task<List<Jogo>> GetAllAsync()
        {
            var cached = await _cache.GetStringAsync(CacheKey);
            if (cached is not null)
                return JsonSerializer.Deserialize<List<Jogo>>(cached);

            var jogos = await _repo.GetAll();

            await _cache.SetStringAsync(CacheKey, JsonSerializer.Serialize(jogos),
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                });

            return jogos;
        }

        public async Task<bool> CreateAsync(Jogo jogoObj)
        {
            if (jogoObj.Titulo.IsNullOrEmpty())
                throw new Exception("Sem título");

            if (jogoObj.Preco <= 0)
                throw new Exception("Preço não informado");

            var result = await _repo.Create(jogoObj);
            await _cache.RemoveAsync(CacheKey);
            return result;
        }

        public async Task<bool> UpdateAsync(Jogo jogoObj)
        {
            if (jogoObj.Id <= 0)
                throw new Exception("Jogo não encontrado");

            if (jogoObj.Titulo.IsNullOrEmpty())
                throw new Exception("Sem título");

            if (jogoObj.Preco <= 0)
                throw new Exception("Preço não informado");

            var existe = await _repo.GetById(jogoObj.Id);

            if (existe is null)
                throw new Exception("Jogo não encontrado");

            var result = await _repo.Update(jogoObj);
            await _cache.RemoveAsync(CacheKey);
            return result;
        }

        public async Task<bool> DeleteByIdAsync(int id)
        {
            if (id <= 0)
                return false;

            var result = await _repo.DeleteById(id);
            await _cache.RemoveAsync(CacheKey);
            return result;
        }
    }
}
