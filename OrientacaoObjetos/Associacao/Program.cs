
Fornecedor fornecedor1 = new Fornecedor("Empresa 1", "111111111111");
Produto produto1 = new Produto("Produto 1", 10.20);
Categoria categoria1 = new Categoria("Categoria 1");

// Associação Bilateral Produto -> Fornecedor
produto1.Fornecedores.Add(fornecedor1);
// Associação Unilateral Produto -> Categoria
produto1.CategoriaProduto = categoria1;

// Associação Bilateral Forncedor -> Produto
Fornecedor fornecedor2 = new Fornecedor("Empresa 2", "222222222222");
Produto produto2 = new Produto("Produto 2", 15.50);
Produto produto3 = new Produto("Produto 3", 100);

fornecedor2.Produtos.Add(produto2);
fornecedor2.Produtos.Add(produto3);

Console.WriteLine($"Nome: {produto1.Nome}" +
    $"\nPreço: {produto1.Preco}" +
    $"\nCategoria: {produto1.CategoriaProduto.Descritivo}");

foreach (var fornecedor in produto1.Fornecedores)
{
    Console.WriteLine($"Razão Social: {fornecedor.RazaoSocial}\n CNPJ: {fornecedor.Cnpj}");
}

Console.WriteLine("Outro lado do Bilateral:");
Console.WriteLine($"Razão Social: {fornecedor2.RazaoSocial}\n CNPJ: {fornecedor2.Cnpj}");

foreach (var produto in fornecedor2.Produtos)
{
    Console.WriteLine($"Nome: {produto.Nome}\n Preço: {produto.Preco}");
}

public class Produto(string nome, double preco)
{
    public string? Nome { get; set; } = nome;
    public double Preco { get; set; } = preco;
    public Categoria? CategoriaProduto { get; set; }

    public List<Fornecedor> Fornecedores = [];
}

public class Categoria
{
    public Categoria(string descritivo)
    {
        Descritivo = descritivo;
    }
    public string? Descritivo { get; set; }
}

public class Fornecedor
{
    public Fornecedor(string razaoSocial, string cnpj)
    {
        RazaoSocial = razaoSocial;
        Cnpj = cnpj;
    }

    public string? RazaoSocial { get; set; }
    public string? Cnpj { get; set; }
    public List<Produto> Produtos = [];
}