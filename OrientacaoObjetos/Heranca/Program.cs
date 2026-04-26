
Aluno aluno1 = new Aluno("Paulo", "111.111.111-11", "0201392511026");
Console.WriteLine($"Nome: {aluno1.Nome}\nCPF: {aluno1.Cpf}\nRA: {aluno1.Ra}");

Console.WriteLine("Digite o nome do professor:");
var nomeProf = Console.ReadLine();
Console.WriteLine("Digite o CPF do professor:");
var cpfProf = Console.ReadLine();
Console.WriteLine("Digite a titulação do professor:");
var tituloProf = Console.ReadLine();

Professor prof1 = new Professor(nomeProf, cpfProf, tituloProf);
Professor.Exibir(prof1);

public class Pessoa
{
    public Pessoa(string? nome, string? cpf)
    {
        Nome = nome;
        Cpf = cpf;
    }

    public string? Nome { get; set; }
    public string? Cpf { get; set; }
}

public class Aluno : Pessoa
{
    public Aluno(string? nome, string? cpf, string? ra) : base(nome, cpf)
    {
        Ra = ra;
    }

    public string? Ra { get; set; }
}

public class Professor : Pessoa
{
    public Professor(string? nome, string? cpf, string? titualacao) : base(nome, cpf)
    {
        Titulacao = titualacao;
    }

    public static void Exibir(Professor prof) => Console.WriteLine($"Nome: {prof.Nome}\nCPF: {prof.Cpf}\nTitulação: {prof.Titulacao}");

    public string? Titulacao { get; set; }
}
