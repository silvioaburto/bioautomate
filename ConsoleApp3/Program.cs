using System.Linq;

namespace ConsoleApp3
{
    internal class Program
    {
        static List<int> list1 = new List<int>() { 1, 2, 3, 0, 0, 0 };
        static List<int> list2 = new List<int>() { 2, 5, 6 };

        public static int[] JointListsAndSort(List<int> l1, List<int> l2)
        {
            l1.AddRange(l2);
            l1.Sort();
            l1 = l1.
                Where(x=> x > 0).
                ToList();
            Console.WriteLine($"{string.Join(",", l1)}");
            return l1.ToArray();
        }

        static void Main(string[] args)
        {
            JointListsAndSort(list1, list2);
        }
    }
}