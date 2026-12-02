Console.WriteLine("Digite a Nota do Teste: ");
if (!double.TryParse(Console.ReadLine(), out double notaTeste))
{
    Console.WriteLine("Entrada inválida.");
    return;
}
Console.WriteLine("Digite a Nota do Trabalho: ");
if (!double.TryParse(Console.ReadLine(), out double notaTrabalho))
{
    Console.WriteLine("Entrada inválida.");
    return;
}
double media = (notaTeste * 0.6) + (notaTrabalho * 0.4);
Console.WriteLine($"A média do aluno é: {media}");