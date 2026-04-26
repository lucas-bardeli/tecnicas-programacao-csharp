using System.Collections;

// ArrayList
ArrayList lista = new ArrayList(5);
ArrayList lista2 = new(2);

lista.Add("Maria");
lista.Add(18);
lista.Add(1.75);
lista.Add(true);
lista.Add(null);
lista.Insert(3, 65);

int[] array1 = { 1, 2, 3 };

// Adiciona uma coleção no final do ArrayList
lista.AddRange(array1);
// Adiciona uma coleção a partir do índice especificado
lista.InsertRange(0, array1);

Console.WriteLine("\nAdições:\n");
foreach (var dado in lista)
{
    Console.WriteLine(dado);
}

// Remove - Remove um elemento do ArrayList específico
lista.Remove("Maria");

// RemoveAt - Remove de um índice específico
lista.RemoveAt(0);

// RemoveRange - Inciar o Remove de um índice e a partir dele
lista.RemoveRange(2, 4);

Console.WriteLine("\nRemoções:\n");
foreach (var dado in lista)
{
    Console.WriteLine(dado);
}

var lista3 = new ArrayList() { "Maria", "Paulo", "Ana" };
lista3.Sort();
var res1 = lista3.Contains("a");

Console.WriteLine("\nSort:\n");
foreach (var dado in lista3)
{
    Console.WriteLine(dado);
}

if (res1)
{
    Console.WriteLine("Contém.");
}
else
{
    Console.WriteLine("Não Contém.");
}

lista3.Clear();
foreach (var dado in lista3)
{
    Console.WriteLine(dado);
}