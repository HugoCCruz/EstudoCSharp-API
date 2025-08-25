using System.Text.Json.Serialization;

namespace SpotiSound.Modelos;

internal class Musica
{
    private string[] NotasMusicais = 
    { 
        "C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B" 
    };
    [JsonPropertyName("song")]
    public string? Nome { get; set; }
    [JsonPropertyName("artist")]
    public string? Artista { get; set; }
    [JsonPropertyName("duration_ms")]
    public int Duracao { get; set; }
    [JsonPropertyName("genre")]
    public string? Genero { get; set; }
    [JsonPropertyName("key")]
    public int Key { get; set; }

    public string? Tonalidade
    {
    
        get
        {
            return NotasMusicais[Key];
        }
    }

    public void ExibirDetalhes()
    {

        Console.WriteLine($"Artista: {Artista}");
        Console.WriteLine($"Musica: {Nome}");
        Console.WriteLine($"Duração: {(Duracao / 1000) /60}min");
        Console.WriteLine($"Gênero: {Genero}");
        Console.WriteLine($"Tonalidade: {Tonalidade}");
        Console.WriteLine("----------");
    }
}
