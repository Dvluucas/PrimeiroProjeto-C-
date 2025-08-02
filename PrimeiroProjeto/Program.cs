double peso = 0;
double altura = 0;
Console.WriteLine("Qual teu peso:");
peso = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Qual tua altura:");
altura = Convert.ToDouble(Console.ReadLine());  

Console.WriteLine($"Seu IMC é entao: " + (peso / (altura * altura)));

// Criar um conversor de temperaturas.

double C, F;

Console.WriteLine("Digite a temperatura em graus Celsius: ");
C = Convert.ToDouble(Console.ReadLine());

F = (C * 1.8) + 32;

Console.WriteLine($"A temperatura em graus Fahrenheit é: {F}ºF");
// saudaçoes e idade
Console.WriteLine("Escreva seu nome:");
var nome = Console.ReadLine();

Console.WriteLine("Escreva sua idade:");
int idade = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Escreva sua altura:");

double novaAltura = Convert.ToDouble(Console.ReadLine());

altura = novaAltura;

Console.WriteLine($"Olá {nome}! Você tem {idade} anos e mede {altura}m.");

Console.WriteLine("Digite sua idade:");
int Idade = Convert.ToInt32(Console.ReadLine());

if (idade >= 18)
{
    Console.WriteLine("Você é maior de idade!");
}
else
{
    Console.WriteLine("Você é menor de idade!");
}

