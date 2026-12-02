double bilhete;
Console.WriteLine("Digite a Sua Idade: ");
if (!int.TryParse(Console.ReadLine(), out int idade) || idade < 0)
{
   Console.WriteLine("Valor Inválido");
   return;
}
Console.WriteLine("Você é Estudante ( S / N ): ");
string estudante = (Console.ReadLine() ?? "").ToUpper().Trim();
if (estudante != "S" && estudante != "N")
{
   Console.WriteLine("Valor Inválido");
   return;
}
if (idade == 0)
{
   bilhete = 0;
} else if (idade < 12)
{
   bilhete = 3;
} else if (idade < 25 && estudante == "S")
{
   bilhete = 5;
} else if (idade < 65)
{
   bilhete = 6;
} else
{
   bilhete = 4;
}
Console.WriteLine($"O Preço do Bilhete é {bilhete}");