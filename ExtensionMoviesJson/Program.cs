using System.Text.Json;

namespace ExtensionMoviesJson
{
    internal class Program
    {
        struct Film
        {
            public string title { get; set; }
            public string director { get; set; }
            public int yearOfRelease { get; set; }
        }

        static void Main(string[] args)
        {
            Film film = JsonSerializer.Deserialize<Film>(
                File.ReadAllText("film.json"),
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }
            );
        }
    }
}
