using System;

namespace SchoolPatterns.Structural
{
    // Старый интерфейс
    public interface IOldPrinter
    {
        void PrintText(string text);
    }

    public class OldPrinter : IOldPrinter
    {
        public void PrintText(string text)
        {
            Console.WriteLine($"Old Printer: {text}");
        }
    }

    // Новый интерфейс
    public interface INewPrinter
    {
        void Print(string text);
    }

    public class PrinterAdapter : INewPrinter
    {
        private IOldPrinter oldPrinter;
        public PrinterAdapter(IOldPrinter printer) => oldPrinter = printer;
        public void Print(string text) => oldPrinter.PrintText(text);
    }

    // Демонстрация
    public class AdapterDemo
    {
        public static void Run()
        {
            Console.WriteLine("--> Adapter Pattern Demo");
            IOldPrinter oldP = new OldPrinter();
            INewPrinter adapter = new PrinterAdapter(oldP);
            adapter.Print("Hello students!");
        }
    }
}