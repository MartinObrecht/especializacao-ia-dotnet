using EspecializacaoIA.Core.TextProcessing;

namespace EspecializacaoIA.App.Examples;

/// <summary>
/// Exemplos de tokenização e processamento de texto
/// </summary>
public class TokenizationExample
{
    /// <summary>
    /// Demonstra tokenização básica
    /// </summary>
    public void RunBasicTokenization()
    {
        Console.WriteLine("=== Exemplo de Tokenização ===");
        
        var tokenizer = new Tokenizer();
        var text = "Machine learning é um campo da inteligência artificial.";
        
        // TODO: Usar o tokenizer quando implementado
        Console.WriteLine($"Texto: {text}");
    }

    /// <summary>
    /// Demonstra TF-IDF
    /// </summary>
    public void RunTfidfExample()
    {
        Console.WriteLine("\n=== Exemplo TF-IDF ===");
        
        var documents = new[]
        {
            "Machine learning é um campo da inteligência artificial.",
            "O aprendizado de máquina permite que computadores aprendam.",
            "Aplicações de ML vão desde recomendações até diagnósticos."
        };

        // TODO: Implementar exemplo TF-IDF
    }
}
