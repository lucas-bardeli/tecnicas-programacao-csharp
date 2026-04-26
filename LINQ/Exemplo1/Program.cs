
int[] numeros = { 1, 2, 3, 4, 5, 6 };

var pares = from n in numeros
            where n % 2 == 0
            select n;

foreach (var n in pares)
{
    Console.WriteLine(n);
}

Console.WriteLine("\nExemplo usando Lambda:");
var pares2 = numeros.Where(n => n % 2 == 0);

foreach (var n in pares2)
{
    Console.WriteLine(n);
}