// See https://aka.ms/new-console-template for more information
using _11Laboratorio;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Ingresa tu deposito");
        int cantidad = int.Parse(Console.ReadLine());
        BankAccount account = new BankAccount("Marco", 0, cantidad);
        Console.WriteLine("Deposito guardado");
        Console.WriteLine(account.author);
        Console.WriteLine(account.balance);
    }
}
