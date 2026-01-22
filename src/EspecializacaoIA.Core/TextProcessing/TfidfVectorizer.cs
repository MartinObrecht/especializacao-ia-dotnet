namespace EspecializacaoIA.Core.TextProcessing;

/// <summary>
/// Implementa vetorização TF-IDF (Term Frequency-Inverse Document Frequency)
/// </summary>
public class TfidfVectorizer
{
    /// <summary>
    /// Treina o vetorizador com uma coleção de documentos
    /// </summary>
    /// <param name="documents">Lista de documentos</param>
    public void Fit(IEnumerable<string> documents)
    {
        // TODO: Implementar cálculo de vocabulário e IDF
        throw new NotImplementedException();
    }

    /// <summary>
    /// Transforma documentos em vetores TF-IDF
    /// </summary>
    /// <param name="documents">Documentos a serem transformados</param>
    /// <returns>Matriz TF-IDF</returns>
    public double[,] Transform(IEnumerable<string> documents)
    {
        // TODO: Implementar transformação TF-IDF
        throw new NotImplementedException();
    }

    /// <summary>
    /// Treina e transforma documentos em um único passo
    /// </summary>
    /// <param name="documents">Documentos</param>
    /// <returns>Matriz TF-IDF</returns>
    public double[,] FitTransform(IEnumerable<string> documents)
    {
        Fit(documents);
        return Transform(documents);
    }
}
