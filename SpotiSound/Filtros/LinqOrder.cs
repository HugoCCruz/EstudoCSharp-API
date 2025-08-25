using SpotiSound.Modelos;

namespace SpotiSound.Filtros;

internal class LinqOrder
{
    public static void ExibirListaDeArtistasOrdenados(List<Musica> musicas)
    {
        var ArtistasOrdenados = musicas
            .OrderBy(musica => musica.Artista)
            .Select(musica => musica.Artista)
            .Distinct()
            .ToList();
        Console.WriteLine("Lista de artistas ordenados");
        foreach (var artista in ArtistasOrdenados)
        {
            Console.WriteLine($"- {artista}");
        }
    }
}
