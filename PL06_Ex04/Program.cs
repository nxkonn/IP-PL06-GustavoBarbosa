Console.WriteLine("Digite o Dividendo da Operação: ");
if (!double.TryParse(Console.ReadLine(), out double dividendo))
{
    Console.WriteLine("Valor inválido para o dividendo.");
    return;
}
Console.WriteLine("Digite o Divisor da Operação: ");
if (!double.TryParse(Console.ReadLine(), out double divisor) || divisor == 0)
{
    Console.WriteLine("Valor inválido para o divisor.");
    return;
}
double resultado = dividendo / divisor;
Console.WriteLine($"{dividendo} / {divisor} = {Math.Round(resultado)} e o resto da divisão é: {dividendo % divisor}");
Console.WriteLine($"O resultado da divisão é: {resultado}");