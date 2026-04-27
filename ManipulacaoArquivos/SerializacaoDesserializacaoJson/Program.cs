using System.Text.Json;

var caminho = @"C:\tecnicas-programacao-csharp\ManipulacaoArquivos\SerializacaoDesserializacaoJson\pessoas.json";
List<Pessoa> listaPessoas =
[
    new Pessoa { Nome = "Ana", Idade = 20 },
    new Pessoa { Nome = "Carlos", Idade = 21 },
    new Pessoa { Nome = "Sandra", Idade = 19 },
];

// Serialização em arquivo.
if (!File.Exists(caminho))
{
    string jsonString = JsonSerializer.Serialize(listaPessoas, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(caminho, jsonString);
    Console.WriteLine("Arquivo JSON gravado.");
}

// Desserialização em arquivo.
if (File.Exists(caminho))
{
    string conteudo = File.ReadAllText(caminho);
    List<Pessoa> listaConteudo = JsonSerializer.Deserialize<List<Pessoa>>(conteudo);
    Console.WriteLine("\nLista de pessoas:");

    foreach (var pessoa in listaConteudo)
    {
        Console.WriteLine($"Nome: {pessoa.Nome}, idade: {pessoa.Idade}.");
    }
}

public class Pessoa
{
    public string Nome { get; set; }
    public int Idade { get; set; }

    // Construtor padrão (sem argumentos), obrigatório para a desserialização.
    public Pessoa()
    {

    }

    public Pessoa(string nome, int idade)
    {
        Nome = nome;
        Idade = idade;
    }
}