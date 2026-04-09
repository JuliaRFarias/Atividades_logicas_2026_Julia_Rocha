// See https://aka.ms/new-console-template for more information
//Júlia Rocha De Farias
Console.OutputEncoding = System.Text.Encoding.UTF8;
float celsius, resultados;
Console.WriteLine("🌡️ Conversor de Temperatura🌡️");
Console.WriteLine("Conversor de Celsius C° para Fahrenheit F°🔥🌡️🌡️" +
    "\n Digite o Valor em C°:  ");
float.TryParse(Console.ReadLine(), out celsius);
resultados = (celsius * 9 / 5) + 32;
Console.WriteLine($"A converção de C° {celsius}: é F°: {resultados}🤒");
Console.WriteLine("-------------------");

float Fahrenheit, Resultados;
Console.WriteLine("🌡️ Conversor de Temperatura🌡️");
Console.WriteLine("Conversor de Fahrenheit F° para Celsius C° 🔥🌡️🌡️" +
    "\n Digite o Valor em F°:  ");
float.TryParse(Console.ReadLine(), out Fahrenheit);
Resultados = (Fahrenheit - 32) * 5 / 9;
Console.WriteLine($"A converção de F° {Fahrenheit}: é C°: {Resultados}🤒");
Console.WriteLine("-------------------");



float Kelvin, resultado;
Console.WriteLine("🌡️ Conversor de Temperatura🌡️");
Console.WriteLine("Conversor de kelvin K para Celsius C° 🔥🌡️🌡️" +
    "\n Digite o Valor em K:  ");
float.TryParse(Console.ReadLine(), out Kelvin);
resultado = (Kelvin - 273.15f);
Console.WriteLine($"A converção de K {Kelvin}: é C°: {resultado}🤒");
Console.WriteLine("-------------------");


float fahrenheit, Resultado;
Console.WriteLine("🌡️ Conversor de Temperatura🌡️");
Console.WriteLine("Conversor de kelvin K para fahrenheit f° 🔥🌡️🌡️" +
    "\n Digite o Valor em K:  ");
float.TryParse(Console.ReadLine(), out fahrenheit);
Resultado = (fahrenheit - 273.15f) * 9 / 5 + 32;
Console.WriteLine($"A converção de K {Kelvin}: é f°: {Resultado}🤒");
Console.WriteLine("-------------------");
