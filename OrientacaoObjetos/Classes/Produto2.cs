namespace Classes;

public class Produto2
{
    public Produto2(string? nome, double preco, int estoqueMinimo)
    {
        Nome = nome;
        Preco = preco;
        EstoqueMinimo = estoqueMinimo;

    }

    public void Exibir()
    {
        Console.WriteLine($"{Nome}\n{Preco:c}\n{PrecoFinal:c}\n{minimo}");
    }

    private string? nome;
    public string? Nome
    {
        get => nome?.ToUpper();
        set { nome = value; }
    }

    private double preco;
    public double Preco
    {
        get { return preco; }
        set
        {
            if (preco < 5.00)
            {
                preco = 5.00;
            }
            else
            {
                preco = value;
            }
        }
    }

    private double desconto = 0.05;
    public double Desconto { get { return desconto; } }
    public double PrecoFinal { get => Preco - (Preco * Desconto); }

    private int minimo;
    public int EstoqueMinimo { set { minimo = value; } }
}
