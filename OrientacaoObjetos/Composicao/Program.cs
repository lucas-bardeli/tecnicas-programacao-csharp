
Pessoa pessoa1 = new Pessoa("Pietro", 14, "999999999");
pessoa1.SetCelular(14, "888888888");

Console.WriteLine("Composição do lado do TODO: Pessoa (Bilateral) Pessoa -> Celular");
Console.WriteLine($"Nome: {pessoa1.Nome}");
foreach (var cell in pessoa1.Celulares)
{
    Console.WriteLine($"({cell.DDD}) - {cell.Numero}");
}

Pessoa pessoa2 = new Pessoa("Lucas");
Celular celula = new Celular(11, "777777777", pessoa2);
Console.WriteLine("Composição do lado da PARTE: Celular (Bilateral) Celular -> Pessoa");
Console.WriteLine($"Celular: ({celula.DDD}) - {celula.Numero} de: {celula.ProprietarioCelular.Nome}");

class Pessoa
{
    public Pessoa(string nome, int ddd, string numero)
    {
        Nome = nome;
        Celulares.Add(new Celular(ddd, numero));
    }

    public Pessoa(string nome)
    {
        Nome = nome;
    }

    public void SetCelular(int ddd, string numero)
    {
        Celulares.Add(new Celular(ddd, numero));
    }

    public string? Nome { get; set; }
    public List<Celular> Celulares = new List<Celular>();
}

class Celular
{
    public Celular(int ddd, string numero)
    {
        DDD = ddd;
        Numero = numero;
    }

    public Celular(int ddd, string numero, Pessoa pessoa)
    {
        DDD = ddd;
        Numero = numero;
        ProprietarioCelular = pessoa;
    }

    public int DDD { get; set; }
    public string? Numero { get; set; }
    public Pessoa ProprietarioCelular { get; set; }
}