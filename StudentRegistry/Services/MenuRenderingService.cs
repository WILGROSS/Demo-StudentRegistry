using StudentRegistry.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentRegistry.Services
{
    public class MenuRenderingService
    {
        public void RenderMenu()
        {
            Console.WriteLine("Välkommen till elevportalen!\n---------------------");
            Console.WriteLine("1: Registrera en ny elev");
            Console.WriteLine("2: Uppdatera en befintlig elevs information");
            Console.WriteLine("3: Radera en elev från elevregistret");
            Console.WriteLine("4: Visa alla elever");
            Console.WriteLine("5: Stäng ner programmet");
        }

        public void DisplayAllStudentInfo(List<Student> allStudents)
        {
            Console.Clear();
            foreach (Student student in allStudents)
            {
                Console.WriteLine($"Namn: {student.Name}");
                Console.WriteLine($"Ålder: {student.Age}");
                Console.WriteLine($"Skola: {student.School}");
                if (student.IsActive)
                {
                    Console.WriteLine("Status: Aktiv");
                }
                else
                {
                    Console.WriteLine("Status: Inaktiv");
                }
                Console.WriteLine("\n--------------------------------------\n");
            }
        }

        public void ListAllStudents(List<Student> allStudents)
        {
            for (int i = 0; i < allStudents.Count; i++)
            {
                Console.WriteLine($"{i + 1}: {allStudents[i].Name}");
            }
        }
    }
}
