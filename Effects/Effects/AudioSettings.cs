// The audio choices that are remembered between runs, kept in %AppData%\Effects\settings.json.
// The volume is deliberately not saved: the program always starts silent.
using System.Text.Json;

namespace Effects
{
    public sealed record AudioSettings
    {
        public static readonly int[] BufferChoices = [3, 5, 10, 20, 50, 100];

        private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

        /// <summary>Windows device IDs, or null to use the Windows default device. IDs are kept even while a device is unplugged.</summary>
        public string? InputId { get; init; }
        public string? OutputId { get; init; }
        public int BufferMs { get; init; } = 20;
        public bool Exclusive { get; init; }

        public static string DefaultPath =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Effects", "settings.json");

        /// <summary>Returns the standard settings if the file is missing or unreadable.</summary>
        public static AudioSettings Load(string path)
        {
            try
            {
                AudioSettings settings = JsonSerializer.Deserialize<AudioSettings>(File.ReadAllText(path)) ?? new AudioSettings();
                return BufferChoices.Contains(settings.BufferMs) ? settings : settings with { BufferMs = 20 };
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                return new AudioSettings();
            }
        }

        public void Save(string path)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, JsonSerializer.Serialize(this, JsonOptions));
        }
    }
}
