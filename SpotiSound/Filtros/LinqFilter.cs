
using SpotiSound.Modelos;

namespace SpotiSound.Filtros;

internal class LinqFilter
{
    public static void FiltrarGeneros(List<Musica> musicas )
    {
        var GenerosMusicais = musicas.Select(generos => generos.Genero).Distinct().ToList();
        foreach (var genero in GenerosMusicais)
        {
            Console.WriteLine($"- {genero}");
        }

    }
    public static void FiltrarArtistasPorGenero(List<Musica> musicas, string genero)
    {
        var ArtistasPorGenero = musicas
            .Where(musica => musica.Genero!.Contains(genero))
            .Select(musica=> musica.Artista)
            .OrderBy(artista => artista)
            .Distinct()
            .ToList();
        Console.WriteLine($"Exibindo os artisras por gênero musical -> {genero}");
        foreach(var artist in ArtistasPorGenero)
        {
            Console.WriteLine($"- {artist}");
        }
    }
    public static void FiltrarMusicasDeUmArtista(List<Musica> musicas , string nomeDoArtista)
    {
        var MusicasDoArtista = musicas
            .Where(musica => musica.Artista!.Equals(nomeDoArtista)).ToList();
        Console.WriteLine(nomeDoArtista);
        foreach(var musica in MusicasDoArtista)
        {
            Console.WriteLine($"- {musica.Nome}");
        }
            
    }
    public static void FiltrarMusicasPorTonalidade(List<Musica> musicas, string tonalidade)
    {
        var MusicasPorTonalidade = musicas
            .Where(musica => musica.Tonalidade!.Equals(tonalidade))
            .GroupBy(musica => new { musica.Nome, musica.Artista })
            .Select(grupo => grupo.First())
            .ToList();
        Console.WriteLine(MusicasPorTonalidade);
        foreach (var musica in MusicasPorTonalidade)
        {
            Console.WriteLine($"- {musica.Nome} | {musica.Artista}");
        }

    }   
}
