
Console.OutputEncoding = System.Text.Encoding.UTF8;
//Julia Rocha De Farias
Console.WriteLine("O mago Merlin 🧙‍♂️🧙‍♂️ precisa calcular 3 vezes a área de um quadrado 🟥🟥," +
    "vamos ajudar ele ?");
Console.WriteLine("Para isso digite o número que deseja saber da área!");
for (int i = 0; i < 3; i++)
{
    int.TryParse(Console.ReadLine(), out int lado);
    int Área = lado * lado;
    Console.WriteLine("Área :" + Área);
}
Console.WriteLine("______________✨✨✨____________");
Console.WriteLine("a não, você foi amaldiçoado e agora" +
    " precisa combater a maldição criada pelo Deus da profanidade!😮😬");
Console.WriteLine(" Para isso será necessario fazer o círculo de proteção divina, " +
    "mas atenção 🚨, se a area ser menor que 10 você ficará para sempre amaldiçoado!😮 ");
int.TryParse(Console.ReadLine(), out int raio);
float area = (raio * raio) * 3.14f;
Console.WriteLine("area: " + area);

if (area > 10) ;
{
    Console.WriteLine("Você venceu a maldição!😁😍");
}
if (area < 10) ;
{
    Console.WriteLine("Você foi amaldiçoado...🤦‍♀️🤦‍♂️😭😞");
}