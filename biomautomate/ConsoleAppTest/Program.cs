using System;
using Amyris.Device.Controllers.Agilent;

namespace ConsoleAppTest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            VStack vstack = new VStack();
            vstack.ShowDiagnostics();
        }
    }
}
