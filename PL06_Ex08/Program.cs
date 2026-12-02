Console.WriteLine("Iniciando Calculadora");
Console.WriteLine("Digite o primeiro número: ");
if (!double.TryParse(Console.ReadLine(), out double num1))
{
    Console.WriteLine("Número inválido. Encerrando o programa...");
    return;
}
Console.WriteLine("Escolha a operação desejada (+, -, *, /): ");
string operacao = Console.ReadLine() ?? "";
if (operacao != "+" && operacao != "-" && operacao != "*" && operacao != "/")
{
    Console.WriteLine("Operação inválida. Encerrando o programa...");
    return;
}
Console.WriteLine("Digite o segundo número: ");
if (!double.TryParse(Console.ReadLine(), out double num2) || (operacao == "/" && num2 == 0))
{
   if (operacao == "/" && num2 == 0)
   {
      Console.WriteLine("Divisão por zero não é permitida. Encerrando o programa...");
      return;
   } else
   {
      Console.WriteLine("Número inválido. Encerrando o programa...");
      return;
   }
}
switch (operacao)
{
   case "+":
      Console.WriteLine($"{num1} + {num2} = {num1 + num2}");
      break;
   case "-":
      Console.WriteLine($"{num1} - {num2} = {num1 - num2}");
      break;
   case "*":
      Console.WriteLine($"{num1} * {num2} = {num1 * num2}");
      break;
   case "/":
      Console.WriteLine($"{num1} / {num2} = {num1 / num2}");
      break;
}