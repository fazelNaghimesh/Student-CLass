using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_CLass
{
    public class Student
    {
        private List<string> _student = new();

        public Student addone(string name)
        {
            _student.Add(name);
            return this;
        }

        public void Print() => Console.WriteLine($"stunent name : {(_student.Count > 0 ? string.Join(" | ",_student) : " ") }  ");
    }
}
