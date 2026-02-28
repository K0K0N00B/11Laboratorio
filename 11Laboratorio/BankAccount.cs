namespace _11Laboratorio;

public class BankAccount
{
    public string author;
    public int balance;
    public int Deposito;

    public BankAccount(string author, int balance, int deposito)
    {
        this.author = author;
        this.balance = balance + deposito;
        this.Deposito = deposito;
    }
    public BankAccount()
    {
        author = "Marco";
        balance = 0;
        Deposito = 0;
    }

    public void MostrarDeposito()
    {

    }
    public void Deposit(int deposito)
    {
        if (deposito > 0)
        {
            balance += deposito;
        }
        else
        {
            Console.WriteLine("Deposito insufficient");
        } 
    }
}