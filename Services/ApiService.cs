using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using notas_desktop.Models;

namespace notas_desktop.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;
    private string? _token;
    
    // Configure this to match your API URL
    private const string BaseUrl = "https://localhost:7001";

    public ApiService()
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(BaseUrl)
        };
    }

    public void SetToken(string token)
    {
        _token = token;
        _httpClient.DefaultRequestHeaders.Authorization = 
            new AuthenticationHeaderValue("Bearer", token);
    }

    public bool IsAuthenticated => !string.IsNullOrEmpty(_token);

    // Auth
    public async Task<LoginResponse?> LoginAsync(string email, string password)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/auth/login", 
            new LoginRequest { Email = email, Password = password });
        
        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
            if (result != null)
            {
                SetToken(result.Token);
            }
            return result;
        }
        return null;
    }

    // Notas
    public async Task<List<Nota>> GetNotasAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Nota>>("/api/notas") ?? new();
    }

    public async Task<Nota?> CreateNotaAsync(string contenido, int? categoriaId = null)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/notas", 
            new { contenido, categoriaId });
        
        if (response.IsSuccessStatusCode)
            return await response.Content.ReadFromJsonAsync<Nota>();
        return null;
    }

    public async Task<bool> UpdateNotaAsync(int id, string contenido, int? categoriaId = null)
    {
        var response = await _httpClient.PutAsJsonAsync($"/api/notas/{id}", 
            new { contenido, categoriaId });
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteNotaAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"/api/notas/{id}");
        return response.IsSuccessStatusCode;
    }

    // Categorias
    public async Task<List<Categoria>> GetCategoriasAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Categoria>>("/api/categorias") ?? new();
    }

    // Temas
    public async Task<List<Tema>> GetTemasAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Tema>>("/api/temas") ?? new();
    }

    public async Task<Tema?> GetTemaAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<Tema>($"/api/temas/{id}");
    }
}
