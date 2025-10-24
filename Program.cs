using System;
using System.Collections.Generic;

namespace UniversitySystem
{
    // واجهة عامة لأي شخص
    interface IPerson
    {
        void ShowInfo();
    }

    // فئة مجردة
    abstract class Person : IPerson
    {
        private string name;
        private int id;

        public string Name
        {
            get { return name; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                    name = value;
            }
        }

        public int Id
        {
            get { return id; }
        }

        public Person(string n, int i)
        {
            name = n;
            id = i;
        }

        public abstract void ShowInfo();

        public virtual void ShowRole()
        {
            Console.WriteLine("This person belongs to the Syrian Virtual University.");
        }
    }

    // فئة الطالب
    class Student : Person
    {
        private string major;
        private double gpa;

        public string Major
        {
            get { return major; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                    major = value;
            }
        }

        public double GPA
        {
            get { return gpa; }
            private set { gpa = value; }
        }

        public Student(string n, int i, string m) : base(n, i)
        {
            major = m;
            gpa = 0;
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Student: {Name}, ID: {Id}, Major: {Major}, GPA: {GPA}");
        }

        public override void ShowRole()
        {
            Console.WriteLine($"{Name} is a student.");
        }

        public void UpdateGPA(double newGpa)
        {
            if (CheckData.IsValidGpa(newGpa))
            {
                GPA = newGpa;
                if (GpaChanged != null)
                    GpaChanged(this, EventArgs.Empty);
            }
            else
            {
                Console.WriteLine("GPA value not valid.");
            }
        }

        public event EventHandler GpaChanged;
    }

    // فئة المدرس
    class Teacher : Person
    {
        private string dept;

        public string Department
        {
            get { return dept; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                    dept = value;
            }
        }

        public Teacher(string n, int i, string d) : base(n, i)
        {
            dept = d;
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Teacher: {Name}, ID: {Id}, Department: {Department}");
        }

        public override void ShowRole()
        {
            Console.WriteLine($"{Name} teaches students.");
        }
    }

    // فئة ساكنة للتحقق من القيم
    static class CheckData
    {
        public static bool IsValidGpa(double value)
        {
            return value >= 0 && value <= 4;
        }
    }

    // فئة ساكنة لحساب عدد الأشخاص
    static class Counter
    {
        public static int Count { get; private set; }

        public static void Add()
        {
            Count++;
        }
    }

    class Program
    {
        static void Main()
        {
            List<Person> list = new List<Person>();

            Student s1 = new Student("Maias", 259424, "TIC-IPG203 F24");
            Student s2 = new Student("Yazan", 241783, "TIC-IPG203 F24");
            Teacher t1 = new Teacher("Dr.Ali", 201, "Information Systems");

            Counter.Add();
            Counter.Add();
            Counter.Add();

            list.Add(s1);
            list.Add(s2);
            list.Add(t1);

            // قمنا هنا بربط الحدث
            s1.GpaChanged += (sender, e) =>
            {
                Console.WriteLine("GPA updated for " + ((Student)sender).Name);
            };

            foreach (var p in list)
            {
                p.ShowInfo();
                p.ShowRole();
                Console.WriteLine();
            }

            Console.WriteLine("Updating GPA...");
            s1.UpdateGPA(3.6);
            s1.ShowInfo();

            Console.WriteLine("\nTotal People: " + Counter.Count);
        }
    }
}
