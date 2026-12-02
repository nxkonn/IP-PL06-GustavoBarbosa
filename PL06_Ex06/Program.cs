Console.WriteLine("Digite a Sua Nota: ");
if (!double.TryParse(Console.ReadLine(), out double nota))
{
   Console.WriteLine("Valor da Nota Inválido");
   return;
}
if (nota < 0 || nota > 20)
{
   Console.WriteLine("Valor da Nota Inválido");
} else if (nota < 10)
{
   Console.WriteLine("Insuficiente");
}  else if (nota < 14)
{
   Console.WriteLine("Suficiente");
}  else if (nota < 17)
{
   Console.WriteLine("Bom");
} else
{
   Console.WriteLine("Muito Bom");
}