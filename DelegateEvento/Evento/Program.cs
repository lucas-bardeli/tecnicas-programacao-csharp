
Console.WriteLine("Usando evento.");
Pedido pedido = new Pedido();

// Registrar as classes assinantes
pedido.OnCriarPedido += EnviarEmail.Email;
pedido.OnCriarPedido += EnviarSMS.Sms;

pedido.CriarPedido();
Console.WriteLine("Fim do pedido.");

Console.ReadKey();

delegate void PedidoEvent();

class Pedido
{
    public event PedidoEvent? OnCriarPedido;

    public void CriarPedido()
    {
        Console.WriteLine("Iniciando o criarPedido.");

        if (OnCriarPedido != null)
        {
            OnCriarPedido();
        }
    }
}

class EnviarEmail
{
    public static void Email()
    {
        Console.WriteLine("Email enviado.");
    }
}

class EnviarSMS
{
    public static void Sms()
    {
        Console.WriteLine("SMS enviado.");
    }
}