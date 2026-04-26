
Console.WriteLine("Usando evento.");
Pedido pedido = new Pedido();

// Registrar as classes assinantes
pedido.OnCriarPedido += EnviarEmail.Email;
pedido.OnCriarPedido += EnviarSMS.Sms;

pedido.CriarPedido("orteip@gmail.com", "(14) 99999-9999");
Console.WriteLine("Fim do pedido.");

Console.ReadKey();

class PedidoEventArgs : EventArgs
{
    public string? Email { get; set; }
    public string? Telefone { get; set; }
}

class Pedido
{
    public event EventHandler<PedidoEventArgs>? OnCriarPedido;

    public void CriarPedido(string email, string telefone)
    {
        Console.WriteLine("Iniciando o criarPedido.");

        OnCriarPedido?.Invoke(this, new PedidoEventArgs
        {
            Email = email,
            Telefone = telefone,
        });
    }
}

class EnviarEmail
{
    public static void Email(Object? sender, PedidoEventArgs e)
    {
        Console.WriteLine($"Email enviado para: {e.Email}.");
    }
}

class EnviarSMS
{
    public static void Sms(Object? sender, PedidoEventArgs e)
    {
        Console.WriteLine($"SMS enviado para: {e.Telefone}.");
    }
}