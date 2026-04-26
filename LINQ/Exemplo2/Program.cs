
List<string> nomes = new List<string>() { "Ana", "Maria", "Paulo", "Pedro", "Lais", "Hugo" };

var resultado = from n in nomes
                where n.Contains('o')
                select n;

foreach (var nome in resultado)
{
    Console.WriteLine(nome);
}