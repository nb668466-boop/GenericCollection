using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericCollection
{
    internal class Student
    {
        private string id;
        private string name;
        private int age;
        private int clas;

        

        public Student(string id,string name,int age,int clas )
        {
            this.id = id;
            this.name = name;
            this.age = age;
            this.clas = clas;
        }

        public int getAge() { return age; }
        public string getName() { return name; }


        public void addStudent(Student student, Dictionary<int, List<Student>> scool)
        {
            if (scool.ContainsKey(student.clas))
            {
                scool[student.clas].Add(student);
            }
            else
            {
                scool.Add(student.clas,new List<Student> { student });
            }
               

        }

        
    }
}
