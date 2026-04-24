using System;
enum PaymentType
{
    CreditCardPayment,
    DebitCardPayment,
    DigitalWalletPayment,
    CashPayment

}
abstract class Payment
{
    public double Amount { get; set; }
    public PaymentType Type { get; set; }
    public Payment(double amount, PaymentType type)
    {
        Amount= amount;
        Type = type;
    }
    public abstract void PaymentMethod();
}

class CreditCardPayment :Payment
{
    private int CreditCardPin = 2233;
    private double CreditCardBalance = 1002234.56;
    public CreditCardPayment( double amount, int creditcardpin, double creditcardbalance) :base(amount,PaymentType.CreditCardPayment)
    {
        CreditCardPin = creditcardpin;
        CreditCardBalance = creditcardbalance;
    }
    public override void PaymentMethod()
    {
        try
        {
            Console.Write("Enter Credit Card Pin Number: ");
            int enterpin;
            int.TryParse(Console.ReadLine(), out enterpin);
            if (enterpin != CreditCardPin)
            {
                Console.WriteLine("Invalid Pin Number! Please Try Again.");
                return;
            }
            if (Amount > CreditCardBalance)
            {
                Console.WriteLine("Insufficient Balance!");
                return;
            }
            else
            {
                CreditCardBalance -= Amount;
                Console.WriteLine($"Payment Successful.\nCurrent Credit Card Balance: {CreditCardBalance} BDT");
            }
        }
        catch(Exception)
        {
            Console.WriteLine("An Error Occurred!");
        }

        Console.WriteLine("Thanks For The Payment.");
    }
}
class DebitCardPayment : Payment
{
    private int DebitCardPin = 3591;
    private double DebitCardBalance = 15083;
    public DebitCardPayment(double amount, int debitcardpin, double debitcardbalance) : base(amount, PaymentType.DebitCardPayment)
    {
        DebitCardPin = debitcardpin;
        DebitCardBalance = debitcardbalance;
    }
    public override void PaymentMethod()
    {
        try
        {
            Console.Write("Enter Debit Card Pin Number: ");
            int enterpin;
            int.TryParse(Console.ReadLine(), out enterpin);
            if (enterpin != DebitCardPin)
            {
                Console.WriteLine("Invalid Pin Number! Please Try Again.");
                return;
            }
            if (Amount > DebitCardBalance)
            {
                Console.WriteLine("Insufficient Balance!");
                return;
            }
            else
            {
                DebitCardBalance -= Amount;
                Console.WriteLine($"Payment Successful.\nCurrent Debit Card Balance: {DebitCardBalance} BDT");
            }
        }
        catch (Exception)
        {
            Console.WriteLine("An Error Occurred!");
        }

        Console.WriteLine("Thanks For The Payment.");
    }
}
enum DigitalWallets
{
    Bkash,
    Nagad,
    Rocket,
    GooglePay
}
class DigitalWalletPayment:Payment
{
    public double Balance { get; set; }
    public long Number { get; set; }
    public long Pin { get; set; }
    public DigitalWallets Provider { get; set; }
    public DigitalWalletPayment(double amount, double balance,long number, long pin, DigitalWallets provider): base(amount,PaymentType.DigitalWalletPayment)
    {
        Balance = balance;
        Number = number;
        Pin = pin;
        Provider = provider;
    }
    public override void PaymentMethod()
    {
        switch (Provider)
        {
            case DigitalWallets.Bkash:
                try
                {
                    Console.Write($"Enter Bkash Number: ");
                    long enternumber;
                    long.TryParse(Console.ReadLine(), out enternumber);
                    if (enternumber != Number)
                    {
                        Console.WriteLine("Invalid Bkash Number! Please Try Again.");
                        return;
                    }
                    Console.Write($"Enter Bkash Pin: ");
                    long enterpin;
                    long.TryParse(Console.ReadLine(), out enterpin);
                    if (enterpin != Pin)
                    {
                        Console.WriteLine("Invalid Bkash Pin Number! Please Try Again.");
                        return;
                    }
                    if (Amount > Balance)
                    {
                        Console.WriteLine("Insufficient Balance!");
                        return;
                    }
                    else
                    {
                        Balance -= Amount;
                        Console.WriteLine($"Payment Successful.\nCurrent Bkash Balance: {Balance} BDT");
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine("An Error Occurred!");
                }
                Console.WriteLine("Thanks For The Payment.");
                break;
            case DigitalWallets.Nagad:
                try
                {
                    Console.Write($"Enter Nagad Number: ");
                    long enternumber;
                    long.TryParse(Console.ReadLine(), out enternumber);
                    if (enternumber != Number)
                    {
                        Console.WriteLine("Invalid Nagad Number! Please Try Again.");
                        return;
                    }
                    Console.Write($"Enter Nagad Pin: ");
                    long enterpin;
                    long.TryParse(Console.ReadLine(), out enterpin);
                    if (enterpin != Pin)
                    {
                        Console.WriteLine("Invalid Nagad Pin Number! Please Try Again.");
                        return;
                    }
                    if (Amount > Balance)
                    {
                        Console.WriteLine("Insufficient Balance!");
                        return;
                    }
                    else
                    {
                        Balance -= Amount;
                        Console.WriteLine($"Payment Successful.\nCurrent Nagad Balance: {Balance} BDT");
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine("An Error Occurred!");
                }

                break;
            case DigitalWallets.Rocket:
                try
                {
                    Console.Write("Enter Rocket Number: ");
                    long enternumber;
                    long.TryParse(Console.ReadLine(), out enternumber);
                    if (enternumber != Number)
                    {
                        Console.WriteLine("Invalid Rocket Number! Please Try Again.");
                        return;
                    }
                    Console.Write($"Enter Rocket Pin: ");
                    long enterpin;
                    long.TryParse(Console.ReadLine(), out enterpin);
                    if (enterpin != Pin)
                    {
                        Console.WriteLine("Invalid Rocket Pin! Please Try Again.");
                        return;
                    }
                    if (Amount > Balance)
                    {
                        Console.WriteLine("Insufficient Balance!");
                        return;
                    }
                    else
                    {
                        Balance -= Amount;
                        Console.WriteLine($"Payment Successful.\nCurrent Rocket Balance: {Balance} BDT");
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine("An Error Occurred!");
                }
                break;
            case DigitalWallets.GooglePay:
                try
                {
                    Console.Write($"Enter GooglePay Number: ");
                    long enternumber;
                    long.TryParse(Console.ReadLine(), out enternumber);
                    if (enternumber != Number)
                    {
                        Console.WriteLine("Invalid GooglePay Number! Please Try Again.");
                        return;
                    }
                    Console.Write("Enter GooglePay Pin: ");
                    long enterpin;
                    long.TryParse(Console.ReadLine(), out enterpin);
                    if (enterpin != Pin)
                    {
                        Console.WriteLine("Invalid GooglePay Pin Number! Please Try Again.");
                        return;
                    }
                    if (Amount > Balance)
                    {
                        Console.WriteLine("Insufficient Balance!");
                        return;
                    }
                    else
                    {
                        Balance -= Amount;
                        Console.WriteLine($"Payment Successful.\nCurrent GooglePay Balance: {Balance} BDT");
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine("An Error Occurred!");
                }
                break;
            default:
                Console.WriteLine("Invalid Digital Wallet Provider");
                break;
        }
    }
}
class CashPayment : Payment
{
    public CashPayment(double amount) : base(amount, PaymentType.CashPayment)
    {
    }
    public override void PaymentMethod()
    {
        Console.WriteLine($"Please Pay {Amount} BDT in Cash.");
        Console.WriteLine("Thanks For The Payment.");
    }
}
class PaymentSystem
{
    static void Main()
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("__POS Machine__\n");
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.Write("Enter Payment Amount in BDT: ");
        double amount;
        double.TryParse(Console.ReadLine(), out amount);
        Console.ForegroundColor = ConsoleColor.DarkBlue;
        Console.Write("Select Payment Method:\n 1. Credit Card\n 2. Debit Card\n 3. Digital Wallet\n 4. Cash Payment\n");
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.Write("Enter Your Choice: ");
        Payment payment = null;
        int choice;
        int.TryParse(Console.ReadLine(), out choice);
        switch(choice)
        {
            case 1:
                payment = new CreditCardPayment(amount, 2233, 1002234.56);
                break;
            case 2:
                payment = new DebitCardPayment(amount, 3591, 1583.90);
                break;
            case 3:
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.Write($"Select Digital Wallet Provider:\n");
                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                Console.WriteLine("1. Bkash");
                Console.WriteLine("2. Nagad");
                Console.WriteLine("3. Rocket");
                Console.WriteLine("4. GooglePay");
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.Write("Select Option: ");
                int walletchoice;
                int.TryParse(Console.ReadLine(), out walletchoice);
                switch(walletchoice)
                {
                    case 1:
                        payment=new DigitalWalletPayment(amount, 2505.34, 01754070249L, 58845, DigitalWallets.Bkash);
                        break;
                    case 2:
                        payment = new DigitalWalletPayment(amount, 2034, 01816770249L, 22103, DigitalWallets.Nagad);
                        break;
                    case 3:
                        payment = new DigitalWalletPayment(amount, 750.97, 01816921781L, 24599, DigitalWallets.Rocket);
                        break;
                    case 4:
                        payment = new DigitalWalletPayment(amount, 2905.55, 01725263752L, 8885, DigitalWallets.GooglePay);
                        break;
                    default:
                        Console.WriteLine("Invalid Choice");
                        break;
                }
                break;
            case 4:
                payment=new CashPayment(amount);
                break;
            default:
                Console.WriteLine("Invalid Choice");
                break;
        }
        if (payment != null)
        {
            payment.PaymentMethod();
        }
        Console.WriteLine("Thanks For Using The POS Machine.");
    }
}
