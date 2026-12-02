int idade;
Console.WriteLine("Idade: ");
idade = int.Parse(Console.ReadLine() ?? "");
if (idade == 18)
{
   Console.WriteLine("Acabaste de fazer 18 anos");
}
else
{
   Console.WriteLine("Não tens 18 anos");
}
