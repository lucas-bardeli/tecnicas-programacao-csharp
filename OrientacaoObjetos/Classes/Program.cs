// usando
using Classes;

Produto produto1 = new Produto();
produto1.Nome = "Borrachão";
produto1.Preco = 50.90;

Produto produto2 = new Produto("Lapão", 3.59);

// produto1
Console.WriteLine("Nome: " + produto1.Nome);
Console.WriteLine($"Preço: {produto1.Preco}");

// produto2
Console.WriteLine("Nome: " + produto2.Nome);
Console.WriteLine($"Preço: {produto2.Preco}");

// Classe Produto2
Produto2 produto3 = new("Canetão", 4.60, 100);
produto3.Exibir();

// declarando
public class Produto
{
    public Produto() { }
    public Produto(string nome, double Preco)
    {
        Nome = nome;
        this.Preco = Preco;
    }
    public string? Nome { get; set; }
    public double Preco { get; set; }
}