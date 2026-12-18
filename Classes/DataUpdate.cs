using System;
using System.Collections.Generic;
using System.Text;

namespace Labyr_GameSaveEditor.Classes
{
    public class DataUpdate
    {
        public static string[] LoadPrisoners()
        {
            return File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Data", "Prisoners.txt"))
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Distinct(StringComparer.Ordinal)
                .ToArray();
        }

        public static async Task RefreshPrisonersAsync()
        {
            var dataFolder = Path.Combine(AppContext.BaseDirectory, "Data");
            var settingsJson = await File.ReadAllTextAsync(Path.Combine(dataFolder, "Settings.json"));
            using var settings = System.Text.Json.JsonDocument.Parse(settingsJson);
            var rootPath = settings.RootElement.TryGetProperty("CurrentRootPath", out var value) ? value.GetString() : null;
            if (string.IsNullOrWhiteSpace(rootPath))
            {
                throw new InvalidDataException("Settings.json does not contain a CurrentRootPath value.");
            }

            var prisonersDataFolder = settings.RootElement.TryGetProperty("PrisonersDataPath", out var value2) ? value2.GetString() : null;
            if (string.IsNullOrWhiteSpace(prisonersDataFolder))
            {
                throw new InvalidDataException("Settings.json does not contain a PrisonersDataPath value.");
            }

            var prisonersFolder = Path.Combine(rootPath, prisonersDataFolder);
            var names = Directory.EnumerateFiles(prisonersFolder, "*.asset")
                .Select(p => Path.GetFileName(p).Replace(".asset",""))
                .OrderBy(name => name, StringComparer.OrdinalIgnoreCase);
            await File.WriteAllLinesAsync(Path.Combine(dataFolder, "Prisoners.txt"), names!);
        }
    }
}
