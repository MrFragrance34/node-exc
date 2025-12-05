using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp20
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] ints = { 1, 2, 3 };
            Console.WriteLine(BuildList(ints));

            PrintList(BuildList(ints));

            Console.WriteLine("--------------------------------------------------------------------------------------------");
            Console.WriteLine(FindAvg(BuildList(ints)));
            Console.WriteLine("--------------------------------------------------------------------------------------------");
            Console.WriteLine(FindMax(BuildList(ints)));
            Console.WriteLine("--------------------------------------------------------------------------------------------");
            Console.WriteLine(FindMin(BuildList(ints)));
            Console.WriteLine("--------------------------------------------------------------------------------------------");
            Console.WriteLine(Isinnode(BuildList(ints),2));

        }
        public static Node<int> BuildList(int[] arr)
        {
            Node<int> first = new Node<int>(arr[0]);
            Node<int>  last = first;
            for (int i = 1; i < arr.Length; i++)
            {
                last.SetNext(new Node<int>(arr[i]));
                last=last.GetNext();
            }
            return first;
        }
        public static void PrintList(Node<int> first)
        {
            while (first != null)
            {
                Console.Write(first+"---->");
                first=first.GetNext();
            }
            Console.WriteLine();
        }

        public static double FindAvg(Node<int> lst)
        {
            int count = 0;
            int sum = 0;
            
            while (lst != null)
            {
                sum=sum+lst.GetValue();
                count++;
                lst=lst.GetNext();
            }
            return sum/count;
        }

        public static int FindMax(Node<int> lst) 
        {
            int max = lst.GetValue();
            while (lst != null) 
            {
                if (lst.GetValue() > max)
                {
                    max = lst.GetValue();
                }
                lst=lst.GetNext();
            }
            return max;
        }

        public static int FindMin(Node<int> lst) 
        {
            int min = lst.GetValue();
            while (lst != null)
            {
                if (lst.GetValue() < min)
                {
                    min = lst.GetValue();
                }
                lst = lst.GetNext();
            }
            return min;

        }

        public static bool Isinlist(Node<int> lst,int num)
        {
            
            while (lst != null)
            {
                if (lst.GetValue() ==num)
                {
                    return true;

                }
                lst= lst.GetNext();
            }
            return false;

        }

        public static Node<int> Isinnode(Node<int> lst, int num)
        {

            while (lst != null)
            {
                if (lst.GetValue() == num)
                {
                    return lst;

                }
                lst = lst.GetNext();
            }
            return null;

        }

    }
}
