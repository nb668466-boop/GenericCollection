using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericCollection
{
    internal class Stac2
    {
        public static void stac(string s)
        {

            Stack<char> temp = new Stack<char>();

            for (int i = 0; i < s.Length; i++)
            {
                temp.Push(s[i]);
            }
            
            for(int i=s.Length-1; i>=0; i--)
            {

                s += temp.Pop();
                
            }
            Console.WriteLine(s);
        }
    }
}
