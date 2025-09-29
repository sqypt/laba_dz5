using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace л_дз5
{
    internal class Program
    {
        public delegate void PrintDelegate();
        public delegate double CalculateDelegate();

        private static ExceptionHandler exceptionHandler = new ExceptionHandler();

        private static List<Institut> instituts = new List<Institut>();

        static Program()
        {
            exceptionHandler.ExceptionOccurred += (sender, message) =>
            {
                Console.WriteLine($"Событие исключения: {message}");
                LogException(message);
            };
        }
        static void Main(string[] args)
        {
            string choice = "1";
            while (choice != "0")
            {
                Console.WriteLine("Меню программы");
                Console.WriteLine("1. Добавить факультет");
                Console.WriteLine("2. Добавить курс");
                Console.WriteLine("3. Добавить группу");
                Console.WriteLine("4. Добавить студента");
                Console.WriteLine("5. Посмотреть все данные");
                Console.WriteLine("6. Отличники 1-2 курс");
                Console.WriteLine("7. Протестить интерфейсы и делегаты");
                Console.WriteLine("0. Выход из программы");

                choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            AddInstitut();
                            break;
                        case "2":
                            AddCourse();
                            break;
                        case "3":
                            AddGroup();
                            break;
                        case "4":
                            AddStudent();
                            break;
                        case "5":
                            Display();
                            break;
                        case "6":
                            Report();
                            break;
                        case "7":
                            TestInterfacesAndDelegates();
                            break;
                        case "0":
                            break;
                        default:
                            Console.WriteLine("Нет такого варианта");
                            break;
                    }
                }
                catch (Exceptions ex)
                {
                    Console.WriteLine($"\n❌ Обнаружено исключение: {ex.Message}");
                    exceptionHandler.HandleException(ex);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n⚠️ Неожиданная ошибка: {ex.Message}");
                    LogException($"Неожиданная ошибка: {ex.Message}");
                }
                Console.WriteLine("Нажмите любую клавишу");
                Console.ReadKey();
                Console.Clear();
            }
        }

        static void LogException(string message)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter("exceptions.log", true))
                {
                    writer.WriteLine($"{DateTime.Now}: {message}");
                }
            }
            catch
            { }
        }

        static void TestInterfacesAndDelegates()
        {
            if (instituts.Count == 0)
            {
                Console.WriteLine("Добавьте институт");
                return;
            }

            Group testGroup = instituts.SelectMany(i => i.Courses).SelectMany(c => c.Groups).FirstOrDefault();

            if (testGroup == null)
            {
                Console.WriteLine("Групп нет");
                return;
            }

            Console.WriteLine("---- Тестирование Интерфейсов и Делегатов ----");

            PrintDelegate printDelegate = testGroup.PrintInfo;

            foreach (var student in testGroup.Students)
                printDelegate += student.PrintInfo;

            Console.WriteLine("Многоадресный делегат");
            printDelegate();


            Console.WriteLine("\n" + new string('-', 50));

            CalculateDelegate calculateDelegate = null;

            calculateDelegate += testGroup.CalculateAverage;

            foreach (var student in testGroup.Students)
                calculateDelegate += student.CalculateAverage;

            Console.WriteLine("Результаты CalculateDelegate");
            if (calculateDelegate != null)
            {
                foreach (CalculateDelegate method in calculateDelegate.GetInvocationList())
                {
                    double result = method();
                    Console.WriteLine($"Результат: {result:F2}");
                }
            }

            Console.WriteLine("\n" + new string('-', 50));

            Console.WriteLine("Демонстрация полиморфизма:");

            List<IPrintable> printableObjects = new List<IPrintable>();


            if (instituts.Count > 0)
                printableObjects.Add(instituts[0]);

            if (instituts.Count > 0 && instituts[0].Courses.Count > 0)
                printableObjects.Add(instituts[0].Courses[0]);

            printableObjects.Add(testGroup);

            if (testGroup.Students.Count > 0)
                printableObjects.Add(testGroup.Students[0]);

            foreach (var printable in printableObjects)
            {
                printable.PrintInfo();
            }
        }

        static void AddInstitut()
        {
            DisplayInstitutes();
            Console.WriteLine("Введите институт");
            string faculty = Console.ReadLine();
            instituts.Add(new Institut { Faculty = faculty });
        }
        static void AddCourse()
        {
            DisplayInstitutes();
            Console.WriteLine("Введите номер института: ");
            int faculty = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите номер курса: ");
            int number = int.Parse(Console.ReadLine());

            var institut = instituts[faculty - 1];
            institut.Courses.Add(new Course { Number = number });

        }

        static void AddGroup()
        {
            var course = SelectCourse();
            Console.WriteLine("Введите название группы: ");
            string groupName = Console.ReadLine();
            course.Groups.Add(new Group { Name = groupName });
        }

        static void AddStudent()
        {
            var group = SelectGroup();
            Console.WriteLine("Введите фамилию студента");
            string lastName = Console.ReadLine();
            Console.WriteLine("Введите имя студента:");
            string firstName = Console.ReadLine();
            Console.WriteLine("Введите средний балл:");
            double averageMark = double.Parse(Console.ReadLine(), System.Globalization.CultureInfo.GetCultureInfo("ru-RU"));

            group.Students.Add(new Student
            {
                LastName = lastName,
                FirstName = firstName,
                AverageMark = averageMark
            });
        }

        static void Display()
        {
            foreach (var institut in instituts)
            {
                Console.WriteLine($"Институт: {institut.Faculty}");
                foreach (var course in institut.Courses.OrderBy(c => c.Number))
                {
                    Console.WriteLine($" Курс {course.Number}:");
                    foreach (var group in course.Groups)
                    {
                        Console.WriteLine($" Группа: {group.Name} (Средний балл: {group.AverageMark:F2})");
                        foreach (var student in group.Students.OrderBy(s => s.LastName))
                        {
                            Console.WriteLine($" {student.LastName} {student.FirstName} - {student.AverageMark:F2} " +
                                $" {(student.Excellent ? "(отличник)" : "")}");

                        }
                    }
                }
                Console.WriteLine();
            }
        }

        static void Report()
        {
            var excellentStudents = instituts
           .SelectMany(i => i.Courses
               .Where(c => c.Number == 1 || c.Number == 2)
               .SelectMany(c => c.Groups
                   .SelectMany(g => g.Students
                       .Where(s => s.Excellent)
                       .Select(s => new
                       {
                           Institute = i.Faculty,
                           Course = c.Number,
                           Group = g.Name,
                           Student = s
                       }))))
           .ToList();

            var groupsWithAverage = instituts
            .SelectMany(i => i.Courses
                .SelectMany(c => c.Groups
                    .Select(g => new
                    {
                        Institute = i.Faculty,
                        Course = c.Number,
                        Group = g.Name,
                        AverageGrade = g.AverageMark
                    })))
            .OrderByDescending(x => x.AverageGrade)
            .ToList();

            try
            {
                using (StreamWriter writer = new StreamWriter("C:\\DZ_sem2\\report.txt", false))
                {
                    writer.WriteLine("----- ОТЧЁТ -----");
                    writer.WriteLine();
                    writer.WriteLine("----- Фамилии студентов-отличников на 1 и 2 курсах ------");
                    writer.WriteLine();
                    if (excellentStudents.Count == 0)
                        writer.WriteLine("Отличников не нашлось (((");
                    else
                    {
                        foreach (var student in excellentStudents.OrderBy(s => s.Institute).ThenBy(s => s.Course).ThenBy(s => s.Group))
                        {
                            writer.WriteLine($"{student.Institute}, {student.Course} курс, группа {student.Group}: {student.Student.LastName} {student.Student.FirstName} с баллом {student.Student.AverageMark:F2}");
                        }
                    }
                    writer.WriteLine();
                    writer.WriteLine("----- Средний балл по группам -----");
                    foreach (var group in groupsWithAverage)
                    {
                        writer.WriteLine($"{group.Institute}, {group.Course} курс, группа {group.Group} : {group.AverageGrade:F2}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при записи: {ex.Message}");
            }
        }

        static Institut SelectInstitute()
        {
            DisplayInstitutes();
            Console.Write("Выберите номер института: ");
            int index = int.Parse(Console.ReadLine());
            if (index < 1 || index > instituts.Count)
                throw new IndexOutOfRangeException();

            return instituts[index - 1];
        }

        static Course SelectCourse()
        {
            var institute = SelectInstitute();
            DisplayCourses(institute);
            Console.Write("Выберите номер курса: ");
            int index = int.Parse(Console.ReadLine());
            if (index < 1 || index > institute.Courses.Count)
                throw new IndexOutOfRangeException();

            return institute.Courses[index - 1];
        }

        static Group SelectGroup()
        {
            var course = SelectCourse();
            DisplayGroups(course);
            Console.Write("Выберите номер группы: ");
            int index = int.Parse(Console.ReadLine());
            if (index < 1 || index > course.Groups.Count)
                throw new IndexOutOfRangeException();

            return course.Groups[index - 1];
        }

        static void DisplayInstitutes()
        {
            Console.WriteLine("Список институтов:");
            for (int i = 0; i < instituts.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {instituts[i].Faculty}");
            }
        }

        static void DisplayCourses(Institut institute)
        {
            Console.WriteLine($"Курсы института '{institute.Faculty}':");
            for (int i = 0; i < institute.Courses.Count; i++)
            {
                Console.WriteLine($"{i + 1}. Курс {institute.Courses[i].Number}");
            }
        }

        static void DisplayGroups(Course course)
        {
            Console.WriteLine($"Группы {course.Number} курса:");
            for (int i = 0; i < course.Groups.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {course.Groups[i].Name}");
            }
        }

        static void DisplayStudents(Group group)
        {
            Console.WriteLine($"Студенты группы '{group.Name}':");
            for (int i = 0; i < group.Students.Count; i++)
            {
                var student = group.Students[i];
                Console.WriteLine($"{i + 1}. {student.LastName} {student.FirstName} - {student.AverageMark:F2}");
            }
        }
    }
}
