using System.Text.Json;
namespace SpotiSound.Modelos;

internal class MusicasPreferidas
{
    public List<Musica> listaDeMusicasFavoritas { get; }
    public string? Nome { get; set; }


    public MusicasPreferidas(string nome)
    {
        Nome = nome;
        listaDeMusicasFavoritas = new List<Musica>();

    }

    public void AdicionarMusicasFavoritas(Musica musica)
    {
        listaDeMusicasFavoritas.Add(musica);
    }

    public void ExibirMusicasfavoritas()
    {
        Console.WriteLine($"Musicas Favoritadas de {Nome}:");
        foreach (var musica in listaDeMusicasFavoritas)
        {
            Console.WriteLine($"- {musica.Nome} | {musica.Artista}");
        }
        Console.WriteLine();
    }

    public void GerarArquivoJson()
    {
        string json = JsonSerializer.Serialize(new
        {
            nome = Nome,
            musicas = listaDeMusicasFavoritas
        });
        string nomeDoArquivo = $"Musicas-favoritas-{Nome}.Json";

        File.WriteAllText(nomeDoArquivo, json);
        Console.WriteLine($"O arquivo foi criado com sucesso! em {Path.GetFullPath(nomeDoArquivo)}");
    }
}
