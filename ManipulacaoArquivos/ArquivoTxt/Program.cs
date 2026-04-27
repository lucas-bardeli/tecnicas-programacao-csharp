
var caminho = @"C:\tecnicas-programacao-csharp\ManipulacaoArquivos\ArquivoTxt\arquivo.txt";

if (!File.Exists(caminho))
{
    File.WriteAllText(caminho, "Autor Desconhecido");
}

var novoTexto = "\r\nQuem canta seus males espanta." + Environment.NewLine +
    "Água mole em pedra dura tanto bate até que fura.\r\nEm casa de ferreiro espeto é de pau.";

File.AppendAllText(caminho, novoTexto);
string conteudo = File.ReadAllText(caminho);
Console.WriteLine(conteudo);