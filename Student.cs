using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_1._5_ASD
{
    public class Student
    {
        public string Name;
        public string LastName;
        public string Faculty;
        public int Course;
        public int AVG_Score;
        public bool IsState_Funded;

        public Student(string Name, string LastName, string Faculty, int Course, bool IsState_Funded) 
        {
            this.Name = Name;
            this.LastName = LastName;
            this.Faculty = Faculty;
            this.Course = Course;
            this.IsState_Funded = IsState_Funded;
        }

    }

}
