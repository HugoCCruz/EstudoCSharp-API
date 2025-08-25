using System.Text.Json;
using SpotiSound.Modelos;
using SpotiSound.Filtros;

using (HttpClient client = new HttpClient())
{
    try
    {
        string json = await client.GetStringAsync("https://guilhermeonrails.github.io/api-csharp-songs/songs.json");
        var musicas = JsonSerializer.Deserialize<List<Musica>>(json)!;
        //foreach(var musica in musicas){musica.ExibirDetalhes();}
        //Console.WriteLine($"Musicas: {musicas.Count}");
        //musicas[0].ExibirDetalhes();
        //LinqFilter.FiltrarGeneros(musicas); 
        //LinqOrder.ExibirListaDeArtistasOrdenados(musicas);
        //LinqFilter.FiltrarArtistasPorGenero(musicas, "pop");
        //LinqFilter.FiltrarMusicasDeUmArtista(musicas, "Drake");
        LinqFilter.FiltrarMusicasPorTonalidade(musicas, "C#");

        var musicasFavoritasDoHugo = new MusicasPreferidas("Hugo");
        musicasFavoritasDoHugo.AdicionarMusicasFavoritas(musicas[1]);
        musicasFavoritasDoHugo.AdicionarMusicasFavoritas(musicas[377]);
        musicasFavoritasDoHugo.AdicionarMusicasFavoritas(musicas[4]);
        musicasFavoritasDoHugo.AdicionarMusicasFavoritas(musicas[6]);
        musicasFavoritasDoHugo.AdicionarMusicasFavoritas(musicas[1467]);
        
        musicasFavoritasDoHugo.ExibirMusicasfavoritas();

        musicasFavoritasDoHugo.GerarArquivoJson();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Temos um problema {ex.Message}");
    }
}   
