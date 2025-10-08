using System;
using System.Linq;

namespace PracticeWork3.Task2
{
    class Student
    {
        // Властивості
        public string Name { get; set; } = "";
        public int Age { get; set; }
        public int Course { get; set; }
        public double Rating { get; set; }

        // Закрите поле
        private string Role = "";

        // Масив оцінок
        private int[] marks = new int[10];

        // Індексатор для доступу до оцінок
        public int this[int index]
        {
            get
            {
                if (index < 0 || index >= marks.Length)
                    throw new IndexOutOfRangeException("❌ Неправильний індекс оцінки!");
                return marks[index];
            }
            set
            {
                if (index < 0 || index >= marks.Length)
                    throw new IndexOutOfRangeException("❌ Неправильний індекс оцінки!");
                marks[index] = value;
            }
        }

        // Конструктор з параметрами
        public Student(string name, int age, int course, double rating)
        {
            Name = name;
            Age = age;
            Course = course;
            Rating = rating;
            Role = course <= 4 ? "бакалавр" : "магістр";
        }

        // Конструктор без параметрів
        public Student() { }

        // Метод редагування даних про студента
        public void EditStudent(string name, int age, double rating)
        {
            Name = name;
            Age = age;
            Rating = rating;
        }

        // Визначення ролі залежно від курсу
        public string GetRole(int course)
        {
            Role = course <= 4 ? "бакалавр" : "магістр";
            return Role;
        }

        // Метод виведення повідомлення залежно від рейтингу
        public void Student_Rating()
        {
            switch (Rating)
            {
                case >= 82:
                    Console.WriteLine("🎓 Привіт відмінникам!");
                    break;
                case <= 60:
                    Console.WriteLine("⚠ Перездача! Треба краще вчитися!");
                    break;
                default:
                    Console.WriteLine("🙂 Можна вчитися ще краще!");
                    break;
            }
        }

        // Обчислення середнього рейтингу (без параметра)
        public double StudentRating()
        {
            Rating = marks.Average();
            return Rating;
        }

        // Додатковий метод: показ усіх оцінок
        public void ShowMarks()
        {
            Console.WriteLine($"📚 Оцінки студента {Name}: {string.Join(", ", marks)}");
        }
    }

    // --- Головна програма ---
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Створення та ініціалізація об'єкта
            Student stud = new Student("Вася", 19, 2, 60);

            // Отримання ролі
            string stRole = stud.GetRole(2);
            Console.WriteLine($"Цей студент — {stRole}");

            // Виведення повідомлення за рейтингом
            stud.Student_Rating();

            // Редагування даних
            stud.EditStudent("Петро", 20, 90);
            Console.WriteLine("\nОновлені дані про студента:");
            Console.WriteLine($"Ім'я: {stud.Name}");
            Console.WriteLine($"Вік: {stud.Age}");
            Console.WriteLine($"Курс: {stud.Course}");
            Console.WriteLine($"Рейтинг: {stud.Rating}");

            // Створимо нового студента
            Console.WriteLine("\nСтворимо нову студентку і її оцінки:");

            Student stud1 = new Student { Name = "Аліса", Age = 20, Course = 2 };

            // Заповнення оцінок через індексатор
            int[] newMarks = { 70, 73, 91, 80, 82, 65, 75, 76, 85, 90 };
            for (int i = 0; i < newMarks.Length; i++)
                stud1[i] = newMarks[i];

            // Виведення усіх оцінок
            stud1.ShowMarks();

            // Обчислення середнього рейтингу
            double rating = stud1.StudentRating();
            Console.WriteLine($"\nСередній рейтинг {stud1.Name}: {rating:F2}");

            // Виведення повідомлення про успішність
            stud1.Student_Rating();

            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}
