using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Amyris.Device.Controllers.Agilent;

namespace ConsoleApp1
{
    internal class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            VStack vstack = new VStack();
            vstack.ShowDiagnostics();
        }
    }
}
