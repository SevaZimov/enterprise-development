using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace CarWash.Client.Services;

internal sealed class CarWashApi(HttpClient http)
{
    public Task<T[]> ListAsync<T>(string resource)
    {
        return ReadAsync<T[]>($"api/{resource}");
    }

    public async Task<T> ReadAsync<T>(string path)
    {
        using var response = await http.GetAsync(path);
        await CheckAsync(response);
        try
        {
            return await response.Content.ReadFromJsonAsync(JsonType<T>())
                ?? throw new HttpRequestException("Сервер вернул пустой ответ.");
        }
        catch (JsonException error)
        {
            throw new HttpRequestException("Сервер вернул некорректный ответ.", error);
        }
    }

    public async Task CreateAsync<T>(string resource, T request)
    {
        using var response = await http.PostAsJsonAsync($"api/{resource}", request, JsonType<T>());
        await CheckAsync(response);
    }

    public async Task UpdateAsync<T>(string resource, int id, T request)
    {
        using var response = await http.PutAsJsonAsync($"api/{resource}/{id}", request, JsonType<T>());
        await CheckAsync(response);
    }

    public async Task DeleteAsync(string resource, int id)
    {
        using var response = await http.DeleteAsync($"api/{resource}/{id}");
        await CheckAsync(response);
    }

    private static async Task CheckAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        string? message = null;
        if (response.Content.Headers.ContentType?.MediaType is "application/problem+json" or "application/json")
        {
            try
            {
                var problem = await response.Content.ReadFromJsonAsync(CarWashJsonContext.Default.ApiProblem);
                var errors = problem?.Errors?.Values.SelectMany(messages => messages).Distinct().ToArray();
                message = errors is { Length: > 0 } ? string.Join(" ", errors) : problem?.Title;
            }
            catch (JsonException)
            {
                // Use the status code if the response does not contain problem details.
            }
        }

        throw new HttpRequestException(
            message ?? $"Ошибка сервера ({(int)response.StatusCode}).", null, response.StatusCode);
    }

    private static JsonTypeInfo<T> JsonType<T>()
    {
        return (JsonTypeInfo<T>?)CarWashJsonContext.Default.GetTypeInfo(typeof(T))
            ?? throw new InvalidOperationException($"Не настроен JSON для {typeof(T).Name}.");
    }
}
