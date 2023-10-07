using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioAutomate.Controllers.CLI
{
    public class Class1
    {
        List<int> list1 = new List<int>() { 1, 2, 3, 0, 0, 0 };
        List<int> list2 = new List<int>() { 2, 5, 6 };
        
        public int[] JointListsAndSort(List<int> l1, List<int> l2)
        {
            l1.AddRange(l2);
            l1.Sort();
            Console.WriteLine($"{string.Join(",",l1)}");
            return l1.ToArray();
        }
    }
}
