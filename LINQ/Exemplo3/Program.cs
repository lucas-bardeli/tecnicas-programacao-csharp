
var listaProdutos = Produto.GetProdutos();

//
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("Produtos Eletrônicos:");
Console.ResetColor();

var produtosEletronicos = listaProdutos.Where(p => p.Categoria == "Eletrônicos");
Produto.Mostrar(produtosEletronicos);

//
Console.ForegroundColor = ConsoleColor.Blue;
Console.WriteLine("\nProdutos caros com estoque maior do que 5:");
Console.ResetColor();

var produtosCaros = listaProdutos.Where(p => p.Preco >= 1000 && p.Estoque > 5);
Produto.Mostrar(produtosCaros);

//
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("\nProdutos com estoque menor do que 15 ordenado pelo nome:");
Console.ResetColor();

var estoqueBaixo = listaProdutos.Where(p => p.Estoque < 15).OrderBy(p => p.Nome);
Produto.Mostrar(estoqueBaixo);

//
Console.ForegroundColor = ConsoleColor.Magenta;
Console.WriteLine("\nProdutos ordenados por categoria e nome:");
Console.ResetColor();

var produtosOrdenados = listaProdutos.OrderBy(p => p.Categoria).ThenBy(p => p.Nome);
Produto.Mostrar(produtosOrdenados);

//
Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("\nFiltrando preços menor do que 500 com aumento de 10% ordenado por nome" +
    " e criando um tipo anônimo:");
Console.ResetColor();

var resultado = listaProdutos.Where(p => p.Preco < 500).OrderBy(p => p.Nome)
    .Select(p => new 
    {
        NomeProduto = p.Nome.ToUpper(),
        PrecoModificado = p.Preco * 1.1
    });
Produto.MostrarTipoAnonimo(resultado);

//
Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("\nValor médio dos preços dos eletrônicos:");
Console.ResetColor();

double media = listaProdutos.Where(p => p.Categoria == "Eletrônicos").Average(p => p.Preco);
Console.WriteLine($"Média = {media}");

//
Console.ForegroundColor = ConsoleColor.DarkGreen;
Console.WriteLine("\nSelecionar produtos com preço maior do que 200 com desconto de 20% ordenado pelo preço" +
    " e criando um tipo anônimo:");
Console.ResetColor();

var resultado2 = listaProdutos.Where(p => p.Preco > 200).OrderBy(p => p.Nome)
    .Select(p => new
    {
        NomeProduto = p.Nome.ToUpper(),
        PrecoModificado = p.Preco * 0.8
    });
Produto.MostrarTipoAnonimo(resultado2);

//
public class Produto
{
    public int Id { get; set; }
    public string? Nome { get; set; }
    public double Preco { get; set; }
    public int Estoque { get; set; }
    public string? Categoria { get; set; }

    public static List<Produto> GetProdutos()
    {
        List<Produto> produtos =
        [
            new() { Id = 1, Nome = "Camisa", Preco = 29.99, Estoque = 50, Categoria = "Roupas" },
            new() { Id = 2, Nome = "Meia", Preco = 20.99, Estoque = 100, Categoria = "Roupas" },
            new() { Id = 3, Nome = "Tênis Nike", Preco = 400.50, Estoque = 10, Categoria = "Calçados" },
            new() { Id = 4, Nome = "Celular", Preco = 5000, Estoque = 150, Categoria = "Eletrônicos" },
            new() { Id = 5, Nome = "Mochila", Preco = 150.15, Estoque = 50, Categoria = "Acessórios" },
            new() { Id = 6, Nome = "Relógio", Preco = 320.99, Estoque = 15, Categoria = "Acessórios" },
            new() { Id = 7, Nome = "Cadeira", Preco = 260.20, Estoque = 150, Categoria = "Móveis" },
            new() { Id = 8, Nome = "Mesa", Preco = 930, Estoque = 30, Categoria = "Móveis" },
            new() { Id = 9, Nome = "Smart TV", Preco = 1500.80, Estoque = 5, Categoria = "Eletrônicos" },
            new() { Id = 10, Nome = "Notebook", Preco = 6900.75, Estoque = 100, Categoria = "Eletrônicos" },
        ];

        return produtos;
    }

    public static void Mostrar(IEnumerable<Produto> produtos)
    {
        foreach (Produto prod in produtos)
        {
            Console.WriteLine($"{prod.Id} - {prod.Nome} | {prod.Preco} | {prod.Estoque} | {prod.Categoria}.");
        }
    }

    public static void MostrarTipoAnonimo(IEnumerable<dynamic> produtos)
    {
        foreach (var prod in produtos)
        {
            Console.WriteLine($"{prod.NomeProduto} | {prod.PrecoModificado}.");
        }
    }
}