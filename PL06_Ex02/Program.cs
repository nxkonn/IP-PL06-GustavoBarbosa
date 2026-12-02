Console.WriteLine("Este é um Programa de Soma de dois números.");
Console.WriteLine("Digite o primeiro número: ");
if (!int.TryParse(Console.ReadLine(), out int num1))
{
    Console.WriteLine("Entrada inválida.");
    return;
}
Console.WriteLine("Digite o segundo número: ");
if (!int.TryParse(Console.ReadLine(), out int num2))
{
    Console.WriteLine("Entrada inválida.");
    return;
}
int soma = num1 + num2;
Console.WriteLine("A soma do {0} e {1} é: {2}", num1, num2, soma);