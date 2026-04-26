
// Array
int[] numeros = new int[10] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

int[] valores;
valores = new int[3] { 20, 30, 40 };

string[] nomes = new string[5] { "Maria", "Paulo", "Pedro", "Lucas", "João" };

// Classe Array
Array.Reverse(numeros);
Array.Sort(nomes);

int indice = Array.BinarySearch(nomes, "Pedro");
Console.WriteLine($"\n{indice}\n");

// Exibir com foreach
foreach (int v in valores)
{
    Console.WriteLine(v);
}
Console.WriteLine("");

for (int i = 0; i < nomes.Length; i++)
{
    Console.WriteLine(nomes[i]);
}

// Matriz de mais do que uma dimensão
int[,] matriz1;
matriz1 = new int[2, 3];
matriz1[0, 0] = 1;

int[,] matriz2 = new int[3, 2] { { 1, 2 }, { 3, 4 }, { 5, 6 } };

Console.WriteLine("");
for (int i = 0; i < matriz2.GetLength(0); i++)
{
    for (int j = 0; j < matriz2.GetLength(1); j++)
    {
        Console.Write(matriz2[i, j]);
    }
    Console.WriteLine("");
}

Console.WriteLine("");
foreach (var dado in matriz2)
{
    Console.WriteLine(dado);
}