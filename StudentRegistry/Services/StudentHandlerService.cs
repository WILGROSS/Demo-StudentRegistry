using StudentRegistry.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentRegistry.Services
{
    public class StudentHandlerService
    {
        public Student CreateNewStudent(int age, string name, string school, bool isActive)
        {
            Student newStudent = new Student
            {
                Name = name,
                Age = age,
                School = school,
                IsActive = isActive
            };

            return newStudent;
        }

        public void UpdateStudentInfo(Student student, int age, string name, string school, bool isActive)
        {
            student.Name = name;
            student.Age = age;
            student.School = school;
            student.IsActive = isActive;
        }
    }
}
