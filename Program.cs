using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericCollection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int,List<Student>>scool = new Dictionary<int,List<Student>>();
            int d = 1;
            int min = 120;
            string n = "";
            while (d==1) 
            {
                d=int.Parse(Console.ReadLine());
                Console.WriteLine("כל עוד אתה  רוצה להכניס תכתוב 1 שאתה לא רוצה תכתוב  0 הכנס תז שם גיל כיתה ");
                Student s = new Student(Console.ReadLine(), Console.ReadLine(), int.Parse(Console.ReadLine()), int.Parse(Console.ReadLine()));
                s.addStudent(s, scool);
            }


            foreach(var c in scool)
            {
                foreach(var s1 in c.Value)
                {
                    if(s1.getAge()<min)
                    {
                        min= s1.getAge();
                        n=s1.getName();
                    }
                    Console.WriteLine("התלמידה:"+n+ " הצעירה ביותר בכיתה:"+c.Key);
                    min = 120;

                }
            }
           



        }
    }
}
