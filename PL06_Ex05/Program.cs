int hour, minutes, seconds;
Console.WriteLine("Digite o Número de Segundos: ");
if (!int.TryParse(Console.ReadLine(), out int time))
{
   Console.WriteLine("Valor de Segundos Inválido: ");
   return;
}
hour = time / 3600;
minutes = (time % 3600) / 60;
seconds = (time % 3600) % 60;
Console.WriteLine($"{hour}h {minutes}m {seconds}s");