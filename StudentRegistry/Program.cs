using StudentRegistry.Models;
using StudentRegistry.Services;

namespace StudentRegistry
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MenuRenderingService menuRenderingService = new MenuRenderingService();
            InputHandlerService inputHandler = new InputHandlerService();
            StudentHandlerService studentHandler = new StudentHandlerService();
            List<Student> students = new List<Student>();

            while (true)
            {
                Console.Clear();
                menuRenderingService.RenderMenu();

                int menuSelection = inputHandler.GetUserInputAsInt();

                if (menuSelection == 1)
                {
                    Console.Clear();
                    Console.WriteLine("Ange elevens namn");
                    string name = inputHandler.GetUserInput();
                    Console.WriteLine("Ange elevens ålder");
                    int age = inputHandler.GetUserInputAsInt();
                    Console.WriteLine("Ange elevens skola");
                    string school = inputHandler.GetUserInput();
                    Console.WriteLine("Är eleven aktiv? (ja/nej)");
                    bool isActive = inputHandler.GetUserInputAsBool();

                    Student newStudent = studentHandler.CreateNewStudent(age, name, school, isActive);
                    students.Add(newStudent);

                    Console.WriteLine($"\n{newStudent.Name} har lagts till i elevregistret!");
                }
                else if (menuSelection == 2)
                {
                    Console.Clear();
                    Console.WriteLine("Välj en elev att updatera:\n---------------------");
                    menuRenderingService.ListAllStudents(students);

                    int studentIndex = inputHandler.GetUserInputAsInt() - 1;

                    Console.Clear();
                    Console.WriteLine("Ange elevens nya namn");
                    string name = inputHandler.GetUserInput();
                    Console.WriteLine("Ange elevens nya ålder");
                    int age = inputHandler.GetUserInputAsInt();
                    Console.WriteLine("Ange elevens nya skola");
                    string school = inputHandler.GetUserInput();
                    Console.WriteLine("Är eleven aktiv? (ja/nej)");
                    bool isActive = inputHandler.GetUserInputAsBool();

                    studentHandler.UpdateStudentInfo(students[studentIndex], age, name, school, isActive);

                    Console.WriteLine($"\n{students[studentIndex].Name} har uppdaterats i elevregistret!");
                }
                else if (menuSelection == 3)
                {
                    Console.Clear();
                    Console.WriteLine("Välj en elev att radera:\n---------------------");
                    menuRenderingService.ListAllStudents(students);

                    int studentIndex = inputHandler.GetUserInputAsInt() - 1;

                    Console.WriteLine($"\n{students[studentIndex].Name} har raderats från elevregistret!");
                    students.RemoveAt(studentIndex);
                }
                else if (menuSelection == 4)
                {
                    menuRenderingService.DisplayAllStudentInfo(students);
                }
                else if (menuSelection == 5)
                {
                    Console.Clear();
                    Console.WriteLine("--------------------------\nApplikationen stängs nu ner. Hejdå!\n--------------------------");
                    Thread.Sleep(1500);
                    break;
                }

                Console.WriteLine("\nTryck på valfri knapp för att återgå till huvudmenyn");
                Console.ReadKey();
            }
        }
    }
}
