using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Printer
{
    public class PrintJob
    {
        public string DocumentName { get; }
        public int Pages { get; }

        public PrintJob(string documentName, int pages)
        {
            DocumentName = documentName;
            Pages = pages;
        }

        public override string ToString()
        {
            return $"{DocumentName} ({Pages} pages)";
        }
    }
}
