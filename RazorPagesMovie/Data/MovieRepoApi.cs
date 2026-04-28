using System.Net.Http.Json;
using RazorPagesMovie.Models;

namespace RazorPagesMovie.Data
{
    public class MovieRepoApi : IMovieRepo
    {
        private readonly HttpClient _httpClient;

        public MovieRepoApi(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<Movie>> GetAllAsync()
        {
            List<Movie>? movies = await _httpClient.GetFromJsonAsync<List<Movie>>("movies");

            return movies ?? new List<Movie>();
        }

        public async Task<Movie?> GetByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<Movie>($"movie/{id}");
        }

        public async Task<IEnumerable<string>> GetGenresAsync()
        {
            IEnumerable<Movie> movies = await GetAllAsync();

            return movies
                .Select(m => m.Genre)
                .Distinct()
                .OrderBy(g => g)
                .ToList();
        }

        public async Task AddAsync(Movie movie)
        {
            await _httpClient.PostAsJsonAsync("movie", movie);
        }

        public void Update(Movie movie)
        {
            _httpClient.PutAsJsonAsync($"movie/{movie.Id}", movie).Wait();
        }

        public async Task<bool> ExistsAsync(int id)
        {
            Movie? movie = await GetByIdAsync(id);
            return movie != null;
        }

        public void Delete(Movie movie)
        {
            _httpClient.DeleteAsync($"movie/{movie.Id}").Wait();
        }

        public Task SaveAsync()
        {
            return Task.CompletedTask;
        }
    }
}