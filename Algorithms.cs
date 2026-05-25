using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_1._5_ASD
{
    public class Algorithms
    {
        public void SortStudentsByCourse(Student[] students)
        {
            if (students == null || students.Length <= 1)
                return;

            for (int i = 1; i < students.Length; i++)
            {
                Student key = students[i];
                int j = i - 1;

                while (j >= 0 && students[j].Course > key.Course)
                {
                    students[j + 1] = students[j];
                    j--;
                }
                students[j + 1] = key;
            }
        }

        public Student Search1(Student[] students) 
        {
            for (int i = 0; i < students.Length; i++) 
            {
                if (!students[i].IsState_Funded && students[i].Course == 3 && students[i].Faculty == "FKNT") 
                {
                    Student result = students[i];
                    return result;
                }
            }
            return null;
            
        }
    }
}
