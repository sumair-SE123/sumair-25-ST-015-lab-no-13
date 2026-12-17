using DesignPatterns;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Design Patterns");
        //Console.WriteLine("Example of Singleton Design Pattern");
        //// First object request
        //DatabaseConnection db1 =
        //DatabaseConnection.GetInstance();
        //// Second object request
        //DatabaseConnection db2 =
        //DatabaseConnection.GetInstance();
        //db1.ShowMessage();
        //// Check whether both references are same
        //Console.WriteLine(
        //Object.ReferenceEquals(db1, db2)
        //);
        Console.WriteLine("Example of Facade Design Pattern");

        ATMFacade atm = new ATMFacade();
        // One simple method call
        atm.WithdrawMoney();
        Console.ReadLine();
    }

}