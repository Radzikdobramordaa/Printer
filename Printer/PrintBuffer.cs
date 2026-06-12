using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Printer
{
    public sealed class PrintBuffer
    {
        private static readonly PrintBuffer instance = new PrintBuffer();

        private readonly Queue<PrintJob> jobs;

        private PrintBuffer()
        {
            jobs = new Queue<PrintJob>();
        }

        public static PrintBuffer Instance
        {
            get { return instance; }
        }

        public void AddJob(PrintJob job)
        {
            jobs.Enqueue(job);
            Console.WriteLine($"Added to the queue: {job}");
        }

        public void PrintNextJob()
        {
            if (jobs.Count == 0)
            {
                Console.WriteLine("No jobs to print.");
                return;
            }

            PrintJob job = jobs.Dequeue();
            Console.WriteLine($"Printing: {job}");
        }

        public void ShowQueue()
        {
            Console.WriteLine("\nPrint queue:");

            if (jobs.Count == 0)
            {
                Console.WriteLine("Empty");
                return;
            }

            foreach (PrintJob job in jobs)
            {
                Console.WriteLine($"- {job}");
            }
        }
    }
}
