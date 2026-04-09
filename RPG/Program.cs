// See https://aka.ms/new-console-template for more information
//Julia Rocha De Farias
string nome = "Mario";
int ataqueBase = 30;
int bonusArma = 10;
int ataqueTotal = ataqueBase + bonusArma;
double vidaInimigo = 150.5;
double vidaRestante = vidaInimigo - 50.5;
float moedas = 50.5f;
var moedasFinal = moedas * 2f;
long xpTotal = 9000000000;
long mediaXp = xpTotal / 2;
bool entendiMateria = true;
Console.WriteLine("Status do Herói");
Console.WriteLine("Nome: " + nome);
Console.WriteLine("Ataque total: " + ataqueTotal);
Console.WriteLine("Vida restante do inimigo: " + vidaRestante);
Console.WriteLine("Moedas depois da batalha: " + moedasFinal);
Console.WriteLine("Média de XP: " + mediaXp);
Console.WriteLine("Entendi a matéria? " + entendiMateria);
