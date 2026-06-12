using Printer;

class Program
{
    static void Main(string[] args)
    {
        PrintBuffer buffer = PrintBuffer.Instance;

        buffer.AddJob(new PrintJob("Report.pdf", 10));
        buffer.AddJob(new PrintJob("Invoice.docx", 2));
        buffer.AddJob(new PrintJob("Project.pdf", 15));

        buffer.ShowQueue();

        Console.WriteLine();

        buffer.PrintNextJob();
        buffer.PrintNextJob();

        Console.WriteLine();

        buffer.ShowQueue();
    }
}