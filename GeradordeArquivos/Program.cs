using System;
using System.Collections.Generic;

public class Documento
{
    public required string Titulo { get; set; }
    public required string Conteudo { get; set; }
    public required string Formato { get; set; }
    public DateTime DataCriacao { get; set; } = DateTime.Now;

    public override string ToString()
    {
        return $"[{Formato.ToUpper()}] {Titulo}\nData: {DataCriacao:dd/MM/yyyy HH:mm}\n{new string('-', 50)}\n{Conteudo}";
    }
}

public interface ICriadorDocumento
{
    Documento CriarDocumento(string titulo, string conteudo);
}

public interface IExportadorDocumento
{
    void Exportar(Documento documento);
}

public interface IServicoDocumento
{
    Documento Gerar(string titulo, string conteudo);
    void GerarEExportar(string titulo, string conteudo);
}

public class CriadorRelatorioPDF : ICriadorDocumento
{
    public Documento CriarDocumento(string titulo, string conteudo) => new()
    {
        Titulo = titulo,
        Conteudo = $"=== RELATÓRIO PDF ===\n{conteudo}\n=== FIM DO RELATÓRIO ===",
        Formato = "PDF"
    };
}

public class CriadorDocumentoWord : ICriadorDocumento
{
    public Documento CriarDocumento(string titulo, string conteudo) => new()
    {
        Titulo = titulo,
        Conteudo = $"[WORD DOCUMENT]\nTítulo: {titulo}\n\n{conteudo}\n\n[END OF DOCUMENT]",
        Formato = "DOCX"
    };
}

public class CriadorPlanilhaCSV : ICriadorDocumento
{
    public Documento CriarDocumento(string titulo, string conteudo) => new()
    {
        Titulo = titulo,
        Conteudo = $"titulo,conteudo,data\n\"{titulo}\",\"{conteudo}\",\"{DateTime.Now:yyyy-MM-dd}\"",
        Formato = "CSV"
    };
}

public class CriadorEmail : ICriadorDocumento
{
    public Documento CriarDocumento(string titulo, string conteudo) => new()
    {
        Titulo = titulo,
        Conteudo = $"De: sistema@empresa.com\nAssunto: {titulo}\n\nCorpo:\n{conteudo}\n\n--\nEnviado automaticamente pelo Sistema de Documentos",
        Formato = "EMAIL"
    };
}

public class ExportadorConsole : IExportadorDocumento
{
    public void Exportar(Documento documento)
    {
        Console.WriteLine("\n==============================");
        Console.WriteLine("  DOCUMENTO GERADO COM SUCESSO");
        Console.WriteLine("==============================");
        Console.WriteLine(documento.ToString());
        Console.WriteLine("==============================\n");
    }
}

public enum TipoDocumento { PDF, Word, CSV, Email }

public static class FabricaDocumento
{
    public static ICriadorDocumento ObterCriador(TipoDocumento tipo) => tipo switch
    {
        TipoDocumento.PDF => new CriadorRelatorioPDF(),
        TipoDocumento.Word => new CriadorDocumentoWord(),
        TipoDocumento.CSV => new CriadorPlanilhaCSV(),
        TipoDocumento.Email => new CriadorEmail(),
        _ => throw new ArgumentException($"Tipo não suportado: {tipo}")
    };
}

public class ServicoDocumento : IServicoDocumento
{
    private readonly ICriadorDocumento _criador;
    private readonly IExportadorDocumento _exportador;

    public ServicoDocumento(ICriadorDocumento criador, IExportadorDocumento exportador)
    {
        _criador = criador ?? throw new ArgumentNullException(nameof(criador));
        _exportador = exportador ?? throw new ArgumentNullException(nameof(exportador));
    }

    public Documento Gerar(string titulo, string conteudo) =>
        _criador.CriarDocumento(titulo, conteudo);

    public void GerarEExportar(string titulo, string conteudo) =>
        _exportador.Exportar(Gerar(titulo, conteudo));
}

class Program
{
    static void Main()
    {
        IExportadorDocumento exportador = new ExportadorConsole();

        while (true)
        {
            Console.WriteLine("=== GERADOR DE DOCUMENTOS ===");
            Console.WriteLine("Escolha o tipo:");
            Console.WriteLine("  1 - PDF");
            Console.WriteLine("  2 - Word");
            Console.WriteLine("  3 - CSV");
            Console.WriteLine("  4 - Email");
            Console.WriteLine("  0 - Sair");
            Console.Write("\nOpção: ");

            var opcao = Console.ReadLine()?.Trim();
            if (opcao == "0") break;

            TipoDocumento tipo;
            try
            {
                tipo = opcao switch
                {
                    "1" => TipoDocumento.PDF,
                    "2" => TipoDocumento.Word,
                    "3" => TipoDocumento.CSV,
                    "4" => TipoDocumento.Email,
                    _ => throw new Exception("Opção inválida.")
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nErro: {ex.Message}\n");
                continue;
            }

            Console.Write("Título: ");
            var titulo = Console.ReadLine() ?? "";

            Console.Write("Conteúdo: ");
            var conteudo = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(titulo) || string.IsNullOrWhiteSpace(conteudo))
            {
                Console.WriteLine("\nTítulo e conteúdo não podem ser vazios.\n");
                continue;
            }

            var criador = FabricaDocumento.ObterCriador(tipo);
            var servico = new ServicoDocumento(criador, exportador);
            servico.GerarEExportar(titulo, conteudo);
        }

        Console.WriteLine("Encerrando o sistema.");
    }
}