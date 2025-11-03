using System;

namespace DesignPatternsDemo
{
    
    // декоратор система напитков
    

    public interface IBeverage
    {
        double GetCost();          
        string GetDescription();  
    }

    
    public class Coffee : IBeverage
    {
        public double GetCost() => 50.0;
        public string GetDescription() => "Coffee";
    }

    
    public abstract class BeverageDecorator : IBeverage
    {
        protected IBeverage _beverage;
        public BeverageDecorator(IBeverage beverage)
        {
            _beverage = beverage;
        }

        public virtual double GetCost() => _beverage.GetCost();
        public virtual string GetDescription() => _beverage.GetDescription();
    }

    // декоратор для всяких добавок
    public class MilkDecorator : BeverageDecorator
    {
        public MilkDecorator(IBeverage beverage) : base(beverage) { }
        public override double GetCost() => base.GetCost() + 10.0;
        public override string GetDescription() => base.GetDescription() + ", Milk";
    }

    public class SugarDecorator : BeverageDecorator
    {
        public SugarDecorator(IBeverage beverage) : base(beverage) { }
        public override double GetCost() => base.GetCost() + 5.0;
        public override string GetDescription() => base.GetDescription() + ", Sugar";
    }

    public class ChocolateDecorator : BeverageDecorator
    {
        public ChocolateDecorator(IBeverage beverage) : base(beverage) { }
        public override double GetCost() => base.GetCost() + 15.0;
        public override string GetDescription() => base.GetDescription() + ", Chocolate";
    }

    public class VanillaDecorator : BeverageDecorator
    {
        public VanillaDecorator(IBeverage beverage) : base(beverage) { }
        public override double GetCost() => base.GetCost() + 12.0;
        public override string GetDescription() => base.GetDescription() + ", Vanilla";
    }

    public class CinnamonDecorator : BeverageDecorator
    {
        public CinnamonDecorator(IBeverage beverage) : base(beverage) { }
        public override double GetCost() => base.GetCost() + 8.0;
        public override string GetDescription() => base.GetDescription() + ", Cinnamon";
    }


    // адаптер система оплаты


    public interface IPaymentProcessor
    {
        void ProcessPayment(double amount);
        void RefundPayment(double amount);
    }

    // Внутренняя система
    public class InternalPaymentProcessor : IPaymentProcessor
    {
        public void ProcessPayment(double amount)
        {
            Console.WriteLine($"Processing payment of {amount} via Internal Payment System.");
        }

        public void RefundPayment(double amount)
        {
            Console.WriteLine($"Refunding {amount} via Internal Payment System.");
        }
    }

    // Внешняя система A
    public class ExternalPaymentSystemA
    {
        public void MakePayment(double amount)
        {
            Console.WriteLine($"Making payment of {amount} via External Payment System A.");
        }

        public void MakeRefund(double amount)
        {
            Console.WriteLine($"Making refund of {amount} via External Payment System A.");
        }
    }

    // Внешняя система B
    public class ExternalPaymentSystemB
    {
        public void SendPayment(double amount)
        {
            Console.WriteLine($"Sending payment of {amount} via External Payment System B.");
        }

        public void ProcessRefund(double amount)
        {
            Console.WriteLine($"Processing refund of {amount} via External Payment System B.");
        }
    }

    // Адаптер для системы A
    public class PaymentAdapterA : IPaymentProcessor
    {
        private ExternalPaymentSystemA _externalA;
        public PaymentAdapterA(ExternalPaymentSystemA externalA)
        {
            _externalA = externalA;
        }

        public void ProcessPayment(double amount)
        {
            _externalA.MakePayment(amount);
        }

        public void RefundPayment(double amount)
        {
            _externalA.MakeRefund(amount);
        }
    }

    // Адаптер для системы B
    public class PaymentAdapterB : IPaymentProcessor
    {
        private ExternalPaymentSystemB _externalB;
        public PaymentAdapterB(ExternalPaymentSystemB externalB)
        {
            _externalB = externalB;
        }

        public void ProcessPayment(double amount)
        {
            _externalB.SendPayment(amount);
        }

        public void RefundPayment(double amount)
        {
            _externalB.ProcessRefund(amount);
        }
    }

   
    // мэйн
    

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

     
            Console.WriteLine("=== Coffee Customization System ===");

            IBeverage beverage = new Coffee();
            Console.WriteLine($"{beverage.GetDescription()} : {beverage.GetCost()} ₸");

            beverage = new MilkDecorator(beverage);
            beverage = new SugarDecorator(beverage);
            beverage = new ChocolateDecorator(beverage);
            beverage = new VanillaDecorator(beverage);
            beverage = new CinnamonDecorator(beverage);

            Console.WriteLine($"Final: {beverage.GetDescription()} : {beverage.GetCost()} ₸");
            Console.WriteLine();

   
            Console.WriteLine("=== Payment Processing System ===");

            Console.Write("Enter payment system (internal / a / b): ");
            string choice = Console.ReadLine()?.ToLower();

            IPaymentProcessor processor;

            switch (choice)
            {
                case "a":
                    processor = new PaymentAdapterA(new ExternalPaymentSystemA());
                    break;
                case "b":
                    processor = new PaymentAdapterB(new ExternalPaymentSystemB());
                    break;
                default:
                    processor = new InternalPaymentProcessor();
                    break;
            }

            Console.Write("Enter amount to pay: ");
            double amount = Convert.ToDouble(Console.ReadLine());

            processor.ProcessPayment(amount);

            Console.Write("Enter amount to refund: ");
            double refund = Convert.ToDouble(Console.ReadLine());

            processor.RefundPayment(refund);

            Console.WriteLine("\n=== Program Finished ===");
        }
    }
}


// Вывод:

// Первая часть у меня декоратор который создает кофе добавляет к нему молоко свхар шоколад и тд

// а также показывает итоговую стоимость и описание напитка.

// вторая часть адаптер предлагает выбрать систему оплаты а и б

// Производит оплату и возврат через выбранную систему ну и если нужно использует адаптер


