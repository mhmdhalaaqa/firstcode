using System;
using System.ComponentModel.DataAnnotations;
using System.Transactions;

class a
{
    public static void Main(String[] args)
    {
        double passmark = 50;
        int mingradestd = 0;
        double mingrade = 100;
        int maxgradestd = 0;
        double maxgrade = 0;
        double sum = 0;

        Console.WriteLine("Enter the number of students ");
        int x = Convert.ToInt32(Console.ReadLine());
        string[] stdNUM = new string[x];
        double[] stdmark = new double[x];

        for (int i = 0; i < stdNUM.Length; i++)
        {
            Console.WriteLine("enter the sudents name and mark  by order please");
            stdNUM[i] = Console.ReadLine();
            stdmark[i] = Convert.ToDouble(Console.ReadLine());
        }

        for (int i = 0; i < stdmark.Length; i++)
        {
            sum = sum + stdmark[i];
        }
        Console.WriteLine("the avg is: " + sum / x);

        for (int i = 0; i < stdNUM.Length; i++)
        {
            if (stdmark[i] > maxgrade)
            {
                maxgrade = stdmark[i];
                maxgradestd = i;
            }

            if (stdmark[i] < mingrade)
            {
                mingrade = stdmark[i];
                mingradestd = i;
            }
        }

        Console.WriteLine("the highest mark is " + maxgrade + " and the student name is " + stdNUM[maxgradestd]);
        Console.WriteLine("the lowest mark is " + mingrade + " and the student name is " + stdNUM[mingradestd]);

        for (int i = 0; i < stdNUM.Length; i++)
        {
            if (stdmark[i] >= passmark)
            {
                Console.WriteLine("the student " + stdNUM[i] + " is pass");
            }
            else
            {
                Console.WriteLine("the student " + stdNUM[i] + " is fail");
            }
        }
    }
}