// See https://aka.ms/new-console-template for more information
//Júlia Rocha De Farias
Console.WriteLine("--- Calculadora de Juros Simples ---");

try
{
    Console.Write("Capital inicial (R$): ");
    double capital = double.Parse(Console.ReadLine());

    Console.Write("Taxa de juros (em %, ex: 5 para 5%): ");
    double taxa = double.Parse(Console.ReadLine()) / 100;

    Console.Write("Tempo (meses/anos): ");
    double tempo = double.Parse(Console.ReadLine());

    // Fórmula: J = C * i * t
    double juros = capital * taxa * tempo;
    double montante = capital + juros;

    Console.WriteLine("\n--- Resultados ---");
    Console.WriteLine($"Total de Juros: R$ {juros:F2}");
    Console.WriteLine($"Montante Final: R$ {montante:F2}");
}
catch (FormatException)
{
    Console.WriteLine("Erro: Digite apenas números válidos.");
}

