// See https://aka.ms/new-console-template for more information

//Júlia Rocha De Farias
Console.OutputEncoding = System.Text.Encoding.UTF8;

{
    float peso;
    float altura;
    float imc;

    Console.WriteLine("=== Calculadora de IMC  ===");

    Console.Write("Digite seu peso (kg): ");
    peso = float.Parse(Console.ReadLine());

    Console.Write("Digite sua altura (m): ");
    altura = float.Parse(Console.ReadLine());

    imc = peso / (altura * altura);

    Console.WriteLine("Seu IMC é: " + imc);

    if (imc < 18.5)
    {
        Console.WriteLine("Classificação: Magra");
    }
    else if (imc < 25)
    {
        Console.WriteLine("Classificação: Normal");
    }
    else if (imc < 30)
    {
        Console.WriteLine("Classificação: Acima do peso");
    }
    else if (imc < 40)
    {
        Console.WriteLine("Classificação: Obesa");
    }
    else
    {
        Console.WriteLine("Classificação: Obesidade severa");
    }


}
