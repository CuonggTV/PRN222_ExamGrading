using System.Net.Http.Json;

namespace PRN222_ExamGrading.Services;

public class ApiChecker
{
    public async Task<bool> CheckApiResponseAsync(string apiUrl)
    {
        using var client = new HttpClient();
        var response = await client.GetAsync(apiUrl);

        if (!response.IsSuccessStatusCode)
        {
            Console.WriteLine($"❌ {apiUrl} returned {response.StatusCode}");
            return false;
        }

        var data = await response.Content.ReadFromJsonAsync<List<Dictionary<string, object>>>();
        if (data == null || data.Count == 0)
        {
            Console.WriteLine($"❌ {apiUrl} returned no data");
            return false;
        }

        var expectedFields = new[] { "id", "name", "price" };
        var actualKeys = data.First().Keys;

        if (!expectedFields.All(actualKeys.Contains))
        {
            Console.WriteLine($"❌ {apiUrl} missing fields: {string.Join(", ", expectedFields.Except(actualKeys))}");
            return false;
        }

        Console.WriteLine($"✅ {apiUrl} passed BE check!");
        return true;
    }
}