
Console.WriteLine("Usando evento.");
Pedido pedido = new Pedido();

// Registrar as classes assinantes
pedido.OnCriarPedido += EnviarEmail.Email;
pedido.OnCriarPedido += EnviarSMS.Sms;

pedido.CriarPedido();
Console.WriteLine("Fim do pedido.");

Console.ReadKey();

class Pedido
{
    public event EventHandler? OnCriarPedido;

    public void CriarPedido()
    {
        Console.WriteLine("Iniciando o criarPedido.");

        OnCriarPedido?.Invoke(this, EventArgs.Empty);
    }
}

class EnviarEmail
{
    public static void Email(Object? sender, EventArgs e)
    {
        Console.WriteLine("Email enviado.");
    }
}

class EnviarSMS
{
    public static void Sms(Object? sender, EventArgs e)
    {
        Console.WriteLine("SMS enviado.");
    }
}