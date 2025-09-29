using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace л_дз5
{
    public abstract class Exceptions : Exception
    {
        public event EventHandler<string> ExceptionHandled;
        protected Exceptions(string message) : base(message) { }
        protected virtual void OnExceptionHandled(string handlerName)
        {
            ExceptionHandled?.Invoke(this, handlerName);
        }
        public abstract void HandlerException();
    }

    public class StackOverflowException : Exceptions
    {
        public StackOverflowException() : base("Переполнение стека(") { }
        public override void HandlerException()
        {
            Console.WriteLine("Обработка StackOverflowException");
            OnExceptionHandled("StackOverflowHandler");
        }
    }

    public class ArrayTypeMismatchException : Exceptions
    {
        public ArrayTypeMismatchException() : base("Несоответствие типов в массивах данных") { }

        public override void HandlerException()
        {
            Console.WriteLine("Обработка ArrayTypeMismatchException");
            OnExceptionHandled("ArrayTypeMismatchHandler");
        }
    }

    public class DivideByZeroException : Exceptions
    {
        public DivideByZeroException() : base("Деление на ноль") { }
        public override void HandlerException()
        {
            Console.WriteLine("Обработка DivideByZeroException");
            OnExceptionHandled("DivideByZeroException");
        }
    }

    public class IndexOutOfRangeException : Exceptions
    {
        public IndexOutOfRangeException() : base("Выход за границы массива при доступе к данным") { }

        public override void HandlerException()
        {
            Console.WriteLine("Обработка IndexOutOfRangeException");
            OnExceptionHandled("IndexOutOfRangeHandler");
        }
    }

    public class InvalidCastException : Exceptions
    {
        public InvalidCastException() : base("Некорректное преобразование типов в системе") { }

        public override void HandlerException()
        {
            Console.WriteLine("Обработка InvalidCastException");
            OnExceptionHandled("InvalidCastHandler");
        }
    }

    public class OutOfMemoryException : Exceptions
    {
        public OutOfMemoryException() : base("Недостаточно памяти") { }

        public override void HandlerException()
        {
            Console.WriteLine("Обработка OutOfMemoryException");
            OnExceptionHandled("OutOfMemoryHandler");
        }
    }

    public class OverflowException : Exceptions
    {
        public OverflowException() : base("Переполнение при мат. операциях") { }

        public override void HandlerException()
        {
            Console.WriteLine("Обработка OverflowException");
            OnExceptionHandled("OverflowHandler");
        }
    }

    public interface IPrintable { void PrintInfo(); }
    public interface ICalculatable { double CalculateAverage(); }
    internal class Institut : IPrintable
    {
        public string Faculty { get; set; }

        public List<Course> Courses { get; set; } = new List<Course>();

        public void PrintInfo()
        {
            try
            {
                if (Faculty == "recursive")
                    SimulateStackOverflow();

                Console.WriteLine($"Институт: {Faculty}, Количество курсов: {Courses.Count}");
            }
            catch (Exceptions ex)
            {
                throw ex;
            }
        }
        private void SimulateStackOverflow()
        {
            SimulateStackOverflow();
        }
    }

    public class Course : IPrintable
    {
        public int Number { get; set; }
        public List<Group> Groups { get; set; } = new List<Group>();

        public void PrintInfo()
        {
            try
            {
                if (Number < 0)
                    throw new ArrayTypeMismatchException();

                Console.WriteLine($"Курс: {Number}, Количество групп: {Groups.Count}");
            }
            catch (Exceptions ex)
            {
                throw ex;
            }
        }
    }

    public class Group : IPrintable, ICalculatable
    {
        public string Name { get; set; }
        public List<Student> Students { get; set; } = new List<Student>();

        public double AverageMark
        {
            get
            {
                try
                {
                    if (Students == null)
                        throw new DivideByZeroException();
                    if (Students.Count > 1000)
                        throw new OverflowException();
                    return Students.Average(s => s.AverageMark);
                }
                catch (Exceptions ex)
                {
                    throw ex;
                }
            }
        }

        public void PrintInfo()
        {
            try
            {
                if (Name == null)
                    throw new IndexOutOfRangeException();
                Console.WriteLine($"Группа: {Name}, средний балл: {AverageMark:F2}, кол-во студентов: {Students.Count}");
            }
            catch (Exceptions ex)
            {
                throw ex;
            }
            
        }

        public double CalculateAverage()
        {
            return AverageMark;
        }
    }
    public class Student : IPrintable, ICalculatable
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public double AverageMark { get; set; }
        public bool Excellent => AverageMark >= 4.5;

        public void PrintInfo()
        {
            Console.WriteLine($"Студент: {LastName} {FirstName}, средний балл: {AverageMark:F2} {(Excellent ? "отличник" : "")}");
            try
            {
                if (FirstName == "error") throw new InvalidCastException();
                Console.WriteLine($"Студент: {LastName} {FirstName}, Средний балл: {AverageMark:F2} {(Excellent ? "(отличник)" : "")}");
            }
            catch(Exceptions ex)
            {
                throw ex;
            }
        }

        public double CalculateAverage()
        {
            return AverageMark;
        }
    }

    public class ExceptionHandler
    {
        public event EventHandler<string> ExceptionOccurred;

        public void HandleException(Exceptions ex)
        {
            try
            {
                ex.ExceptionHandled += (sender, handlerName) =>
                {
                    ExceptionOccurred?.Invoke(this, $"Исключение обработано: {ex.GetType().Name} с помощью {handlerName}");
                };

                ex.HandlerException();
            }
            catch (Exception innerEx)
            {
                ExceptionOccurred?.Invoke(this, $"Ошибка при обработке исключения: {innerEx.Message}");
            }
        }
    }
}
