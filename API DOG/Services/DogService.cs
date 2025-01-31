using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace Api_dog.Service
{
    public class DogService
    {
    private readonly HttpClient _httpClient;
    private const string DogApiUrl = "https://api.thedogapi.com/v1/breeds/search?q={0}";
    private const string ImageApiUrl = "https://api.thedogapi.com/v1/images/{0}";
    private const string ApiKey = "live_5FNxP7m4M9TO6clyl6bK74QW14IjAJNM5KCMxt3wD0CuixGOY8TX1VeHC4xVK5fx"; 

public DogService(HttpClient httpClient)
{
    _httpClient = httpClient;
    _httpClient.DefaultRequestHeaders.Add("x-api-key" , ApiKey);
}
public async Task<string> ObterImagemAsync(string raca)
{
    try
    {
       
        var url = string.Format(DogApiUrl, raca);
        
        
        var response = await _httpClient.GetAsync(url);
        
        
        if (!response.IsSuccessStatusCode)
            return "Erro ao buscar a raça na API externa.";
        
      
        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        
 
        if (doc.RootElement.GetArrayLength() == 0)
            return "Raça não encontrada.";
        
       
        var breed = doc.RootElement[0];
        if (!breed.TryGetProperty("reference_image_id", out var imageId))
            return "Raça sem imagem.";
        
     
        var imageResponse = await _httpClient.GetAsync(string.Format(ImageApiUrl, imageId.GetString()));
        
        
        if (!imageResponse.IsSuccessStatusCode)
            return "Erro ao buscar a imagem da raça.";
        
       
        var imageJson = await imageResponse.Content.ReadAsStringAsync();
        using var imageDoc = JsonDocument.Parse(imageJson);
        
     
        if (imageDoc.RootElement.TryGetProperty("url", out var imageUrl))
            return imageUrl.GetString();
        
        // Caso não encontre a URL da imagem, retorna uma mensagem de erro.
        return "Raça sem imagem.";
    }
    catch (HttpRequestException ex)
    {
        
        return $"Erro na requisição: {ex.Message}";
    }
    catch (Exception ex)
    {
        
        return $"Erro inesperado: {ex.Message}";
    }
}

    }
}