namespace EspecializacaoIA.Core.Search;

/// <summary>
/// Engine de busca que combina diferentes estratégias de ranking
/// </summary>
public class SearchEngine
{
    /// <summary>
    /// Calcula similaridade de cosseno entre dois vetores
    /// </summary>
    /// <param name="vector1">Primeiro vetor</param>
    /// <param name="vector2">Segundo vetor</param>
    /// <returns>Score de similaridade</returns>
    public double CosineSimilarity(double[] vector1, double[] vector2)
    {
        // TODO: Implementar similaridade de cosseno
        throw new NotImplementedException();
    }

    /// <summary>
    /// Busca documentos usando TF-IDF e similaridade de cosseno
    /// </summary>
    /// <param name="query">Query de busca</param>
    /// <param name="documents">Documentos indexados</param>
    /// <returns>Documentos ordenados por relevância</returns>
    public List<(int Index, double Score)> SearchTfidf(string query, IEnumerable<string> documents)
    {
        // TODO: Implementar busca TF-IDF
        throw new NotImplementedException();
    }
}
