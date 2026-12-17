using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericCollection
{
    internal class stac3
    {
        public static bool stacc(string s)
        {
            Stack<char> temp = new Stack<char>();
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '(' || s[i] == '{' || s[i] == '[')
                {
                    temp.Push(s[i]);
                }
                if (s[i] == ')' || s[i] == '}' || s[i] == ']')
                {
                    if ((temp.Peek() == '('&& s[i] == ')') || (temp.Peek() == '{' && s[i] == '}') || (temp.Peek() == '[' && s[i] == ']'))
                    {
                        temp.Pop();
                    }
                    else
                    {
                        return false;
                    }
                }
                

            }
            return true;
        }
    }
}
