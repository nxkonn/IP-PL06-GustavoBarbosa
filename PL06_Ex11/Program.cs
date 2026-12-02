Console.WriteLine("Iniciando Programa Ano Bissexto");
Console.WriteLine("Digite o Ano: ");
if (!int.TryParse(Console.ReadLine(), out int ano))
{
   Console.WriteLine("Valor Inválido, Encerrando Programa...");
   return;
}
if ((ano % 4 == 0 && ano % 100 != 0) || ano % 400 == 0)
{
   Console.WriteLine($"O ano {ano} é bissexto.");
} else
{
   Console.WriteLine($"O ano {ano} não é bissexto.");
}
