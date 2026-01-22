namespace EspecializacaoIA.Core.Search;

/// <summary>
/// Implementa o algoritmo BM25 para ranking de documentos
/// </summary>
public class BM25Ranker
{
    private readonly double _k1;
    private readonly double _b;

    public BM25Ranker(double k1 = 1.5, double b = 0.75)
    {
        _k1 = k1;
        _b = b;
    }

    /// <summary>
    /// Indexa uma coleção de documentos tokenizados
    /// </summary>
    /// <param name="tokenizedDocuments">Documentos já tokenizados</param>
    public void Index(IEnumerable<List<string>> tokenizedDocuments)
    {
        // TODO: Implementar indexação BM25
        throw new NotImplementedException();
    }

    /// <summary>
    /// Busca documentos relevantes para uma query
    /// </summary>
    /// <param name="query">Query tokenizada</param>
    /// <returns>Scores BM25 para cada documento</returns>
    public double[] Search(List<string> query)
    {
        // TODO: Implementar busca BM25
        throw new NotImplementedException();
    }
}
