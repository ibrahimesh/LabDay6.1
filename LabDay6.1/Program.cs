using System;
using System.Security.Cryptography.X509Certificates;
namespace LabDay6._1
{
    internal class Program
    {

        #region TASK 1.1 
        //static void Main(string[] args)
        //{
        //    Nullable<int> a = null;

        //    if (a.HasValue)
        //    {
        //        a = a.Value;
        //        Console.WriteLine("Has Value");

        //    }
        //    else
        //    {
        //        Console.WriteLine("A is Null! ");
        //    }
        #endregion

        #region task 1.2 
        //public static void Main(string[] args)
        //{
        //  static int SumNullable(int? a , int? b)
        //    {
        //        int x = a ?? 0;
        //        int y = b ?? 0;

        //        return x + y;

        //    }
        //}
        #endregion


        #region task 1.3 

        //public static void Main(string[] args)
        //{
        //    double? a = null;
        //    try
        //    {
        //        a = double.Parse(Console.ReadLine());

        //    }
        //    catch 
        //    {
        //        Console.WriteLine("Imtahan verilmeyib");

        //    }
        //    if (a < 51 )
        //    {
        //        Console.WriteLine("Kesildi");

        //    }
        //    else if (50 < a && a <= 70  )
        //    {
        //        Console.WriteLine("Kafi");
        //    }
        //    else if (71 <= a && a <= 90)
        //    {
        //        Console.WriteLine("Yaxshi");

        //    }
        //    else if (91 <= a && a <= 100)
        //    {
        //      if (a != null)
        //      {
        //            Console.WriteLine("Ela");
        //      }

        //    }







        //}
        #endregion


        #region task 1.4
        //    public static void Main(string[] args)
        //    {
        //        List<Customer> customers = new List<Customer>()
        //            {
        //                new Customer("Ali","Mammadov",null),
        //                new Customer("Veli","Quliyev",30),
        //                new Customer("Eli","Huseynov",22),
        //                new Customer("Aysel","Memmedova",null),
        //                new Customer("Nigar","Ismayilova",27),
        //            };


        //        customers
        //.Select(c => $"Ad: {c.Name}, Soyad: {c.Soyad}, Yas: {(c.Yas.HasValue ? c.Yas.Value.ToString() : "Yas melum deyil")}")
        //.ToList()
        //.ForEach(Console.WriteLine);

        //        int nullYasCount = customers.Count(c => !c.Yas.HasValue);
        //        double averageYas = customers
        //            .Where(c => c.Yas.HasValue)
        //            .Select(c => c.Yas.Value)
        //            .DefaultIfEmpty(0)
        //            .Average();

        //        Console.WriteLine($"Null Yas Count: {nullYasCount}");
        //        Console.WriteLine($"Average Yas: {averageYas}");

        //    }





        #endregion

        #region task 2.1

        //public static void Main(string[] args)
        //{
        //    try
        //    {
        //        Console.WriteLine("2 eded daxil edin:");
        //        int a = int.Parse(Console.ReadLine());
        //        int b = int.Parse(Console.ReadLine());
        //        int result = a / b;


        //        Console.WriteLine($"Netice: {result}");
        //    }
        //    catch
        //    {
        //        throw new DivideByZeroException("Sifira bolme xetasi bas verdi");
        //    }
        //}

        #endregion


        #region task 2.2 
        //public static void Main(string[] args)
        //{
        //    try
        //    {
        //        Console.WriteLine("Yas daxil edin:");
        //        int yas = int.Parse(Console.ReadLine());
        //        Console.WriteLine($"Daxil edilen yas: {yas}");
        //    }
        //    catch
        //    {
        //        throw new FormatException();
        //        Console.WriteLine("Daxil edilən dəyər düzgün deyil.");
        //    }
        //    finally
        //    {
        //        Console.WriteLine("Proqram sona catdi.");
        //    }

        //}
        #endregion


        #region  task 2.3
        //public static void Main(string[] args)
        //{
        //    BankAccount account = new BankAccount("123456789", 500.0);
        //    try
        //    {
        //        Withdraw(account, 600.0);
        //    }
        //    catch 
        //    {
        //        throw new InsufficientFundsException("Hesabda kifayet qeder vesait yoxdur.");
                
        //    }




        //}

        //static void Withdraw(BankAccount account, double amount)
        //{
        //    if (account.Balance == null)
        //    {
        //        throw new InsufficientFundsException("Hesab balansı məlum deyil.");
        //    }
        //    if (amount > account.Balance)
        //    {
        //        throw new InsufficientFundsException("Hesabda kifayət qədər vəsait yoxdur.");
        //    }
        //    account.Balance -= amount;
        //    Console.WriteLine($"Uğurla çıxarış edildi. Yeni balans: {account.Balance}");
        //}



        #endregion

    }

 
    //internal class InsufficientFundsException : Exception
    //{
    //    public InsufficientFundsException()
    //    {
    //    }

    //    public InsufficientFundsException(string? message) : base(message)
    //    {
    //    }

    //    public InsufficientFundsException(string? message, Exception? innerException) : base(message, innerException)
    //    {
    //    }
    //}
}



 



    












    



