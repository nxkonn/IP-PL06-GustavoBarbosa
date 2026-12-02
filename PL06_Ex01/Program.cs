string nome = "";

for (int i = 0; i < 3; i++)
{
   if (i <= 0)
   {
      Console.WriteLine("Digite o seu Nome:");
      nome = Console.ReadLine() ?? "";
   }
   else
   {
      Console.WriteLine("Nome inválido. Digite novamente:");
      nome = Console.ReadLine() ?? "";
   }

   if (nome.Length > 0)
      break; // nome válido, sai do loop
}

if (nome.Length > 0)
{
    nome = char.ToUpper(nome[0]) + nome.Substring(1).ToLower();
    Console.WriteLine("Bem-vindo ao C#, " + nome + "!");
}
else
    Console.WriteLine("Nome não introduzido corretamente.");