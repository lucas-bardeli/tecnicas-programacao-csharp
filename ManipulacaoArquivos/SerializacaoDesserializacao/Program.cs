using System.Text.Json;

var pessoa = new Pessoa { Nome = "Maria", Idade = 21 };

// Serializar
string json = JsonSerializer.Serialize(pessoa);
Console.WriteLine(json);

// Desserialização
var jsonString = "{ \"Nome\": \"João\", \"Idade\": 25 }";

Pessoa pessoaDess = JsonSerializer.Deserialize<Pessoa>(jsonString);
Console.WriteLine(pessoaDess.Nome);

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