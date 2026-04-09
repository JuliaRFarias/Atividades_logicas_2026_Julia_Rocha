// See https://aka.ms/new-console-template for more information
Console.OutputEncoding = System.Text.Encoding.UTF8;
//declaracao de variaveis locais
//Julia Rocha De Farias
float moeda, conversorReal, resultado;
int escolha;
Console.WriteLine("Conversor de Moedas00");
Console.Write("Digite o Valor em Reais que você quer converter: ");
float.TryParse(Console.ReadLine()!, out moeda);
Console.WriteLine("\nDigite 1 para converter para libra\n");
int.TryParse(Console.ReadLine(), out escolha);
switch (escolha)
{
    case 1:
        Console.Write("Digite o valor da libra turismo: ");
        float.TryParse(Console.ReadLine()!.Replace(". ", ","), out conversorReal);
        resultado = moeda / conversorReal;
        Console.WriteLine($"R${moeda} / £{conversorReal} =  £{resultado}");
        break;
    default:
        Console.WriteLine("Digite um valor válido");
        break;
}


