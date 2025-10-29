using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;

public static class LaunchSettingsHelper
{
    public static string GetApplicationUrl(string projectPath)
    {
        try
        {
            var launchSettingsPath = Path.Combine(projectPath, "Properties", "launchSettings.json");
            Console.WriteLine("launch settings path : " + launchSettingsPath);
            if (!File.Exists(launchSettingsPath))
            {
                Console.WriteLine("⚠️ launchSettings.json not found, using default URL.");
                return "https://localhost:5001";
            }

            var jsonText = File.ReadAllText(launchSettingsPath);
            var root = JsonNode.Parse(jsonText);
            var profiles = root?["profiles"]?.AsObject();

            if (profiles == null)
            {
                Console.WriteLine("⚠️ No profiles found in launchSettings.json, using default URL.");
                return "https://localhost:5001";
            }

            // Lấy profile đầu tiên có chứa "applicationUrl"
            foreach (var profile in profiles)
            {
                var appUrl = profile.Value?["applicationUrl"]?.ToString();
                if (!string.IsNullOrWhiteSpace(appUrl))
                {
                    // Có thể chứa nhiều URL phân tách bằng dấu ';'
                    var firstUrl = appUrl.Split(';', StringSplitOptions.RemoveEmptyEntries)[0].Trim();
                    Console.WriteLine($"✅ Found applicationUrl: {firstUrl}");
                    return firstUrl;
                }
            }

            Console.WriteLine("⚠️ No applicationUrl found in profiles, using default URL.");
            return "https://localhost:5001";
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error reading launchSettings.json: {ex.Message}");
            return "https://localhost:5001";
        }
    }
}