using System.Collections;

namespace ArrayListSortCodingFundamentals
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> leetcode300 = new List<int>();
            leetcode300.AddRange(10, 9, 2, 5, 3, 7, 101, 18);
            Console.WriteLine("Cap = " + leetcode300.Capacity);
            leetcode300.Add(2);             //List doubles its Size 8,16,32...
            Console.WriteLine("Cap = 8^2 = " + leetcode300.Capacity);
            ArrayList Arlist = new ArrayList();
            Arlist.AddRange(leetcode300);
            Console.WriteLine("Arlist: ");
            Arlist.Sort();
            int cl = Arlist.Count;
            foreach (var item in Arlist)
            {
                Console.WriteLine("Arlist.Length: " + Arlist[cl - 1]);
                cl--;
            }
            foreach (int i in leetcode300)
            {
                Console.WriteLine("Foreach: " + i);

            }
        }
    }
}
