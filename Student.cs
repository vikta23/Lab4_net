using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentApp
{
    // Абстрактний базовий клас
    public abstract class Student
    {
        private string fullName;
        private string faculty;
        private int course;

        protected List<int> grades = new List<int>();

        public string FullName
        {
            get { return fullName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("ПІБ не може бути порожнім.");
                fullName = value;
            }
        }

        public string Faculty
        {
            get { return faculty; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Факультет не може бути порожнім.");
                faculty = value;
            }
        }

        public int Course
        {
            get { return course; }
            set
            {
                if (value < 1 || value > 6)
                    throw new ArgumentException("Курс має бути в межах від 1 до 6.");
                course = value;
            }
        }

        public Student(string fullName, string faculty, int course)
        {
            FullName = fullName;
            Faculty = faculty;
            Course = course;
        }

        public void AddGrade(int grade)
        {
            if (grade < 0 || grade > 100)
                throw new ArgumentException("Оцінка має бути в межах від 0 до 100.");
            grades.Add(grade);
        }

        public double CalculateAverageGrade()
        {
            if (grades.Count == 0) return 0;
            return grades.Average();
        }

        public abstract double GetRating(); // абстрактний метод для нащадків
    }

    public class Bachelor : Student
    {
        private int creditsPerSemester;

        public int CreditsPerSemester
        {
            get { return creditsPerSemester; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Кредити мають бути більше за 0.");
                creditsPerSemester = value;
            }
        }

        public Bachelor(string fullName, string faculty, int course, int credits)
            : base(fullName, faculty, course)
        {
            CreditsPerSemester = credits;
        }

        public override double GetRating()
        {
            //рейтинг = середній бал * кредити / 30
            return (int)Math.Round(CalculateAverageGrade() * CreditsPerSemester / 30.0);
        }
    }

    public class Master : Student
    {
        private string thesisTopic;
        private int publicationsCount;

        public string ThesisTopic
        {
            get { return thesisTopic; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Тема роботи не може бути порожньою.");
                thesisTopic = value;
            }
        }

        public int PublicationsCount
        {
            get { return publicationsCount; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Кількість публікацій не може бути від’ємною.");
                publicationsCount = value;
            }
        }

        public Master(string fullName, string faculty, int course, string thesisTopic, int publications)
            : base(fullName, faculty, course)
        {
            ThesisTopic = thesisTopic;
            PublicationsCount = publications;
        }

        public override double GetRating()
        {
            // Формула: рейтинг = 10 балів за кожну публікацію + середній бал
            return (int)Math.Round(PublicationsCount * 10 + CalculateAverageGrade());
        }
    }
   
    public static class StudentHelper
    {
        public static Student GetTopStudent(List<Student> students)
        {
            if (students == null || students.Count == 0)
                return null;

            return students.OrderByDescending(s => s.CalculateAverageGrade()).First();
        }
    }
}

