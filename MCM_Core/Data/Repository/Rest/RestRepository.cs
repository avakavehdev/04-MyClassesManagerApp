using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http.Json;

namespace MCM_Core.Data.Repository
{
    public class RestRepository<T> : IRepository<T> where T : class
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public RestRepository(HttpClient httpClient, string endpoint)
        {
            _httpClient = httpClient;
            _baseUrl = endpoint.TrimEnd('/');
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _httpClient.GetFromJsonAsync<IEnumerable<T>>(_baseUrl) ?? new List<T>();
        }

        public async Task<T?> GetByIdAsync(Guid id)
        {
            return await _httpClient.GetFromJsonAsync<T>($"{_baseUrl}/{id}");
        }

        public async Task AddAsync(T entity)
        {
            await _httpClient.PostAsJsonAsync(_baseUrl, entity);
        }

        public async Task AddAsync(List<T> entities)
        {
            await _httpClient.PostAsJsonAsync(_baseUrl, entities);
        }

        public async Task UpdateAsync(T entity)
        {
            await _httpClient.PutAsJsonAsync(_baseUrl, entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _httpClient.DeleteAsync($"{_baseUrl}/{id}");
        }
    }

}
