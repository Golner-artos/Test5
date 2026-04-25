using System;
using System.Collections.Generic;   
using System.Linq;
using System.Text;

namespace Test5
{
    class Program
    {
        static void Main(string[] args)
        {
            User user = new User("Alice", "Alice@example.com", 5);

            Course course1 = new PaidCourse("C# Basics", "Learn the basics of C#", 49.99m);
            Course course2 = new FreeCourse("Introduction to Programming", "Start your programming journey");

            user.AddCourse(course1);
            user.AddCourse(course2);

            user.ListCourses();

            Console.WriteLine("Total Price: " +" " + user.GetTotalPrice().ToString("C"));

            user.RemoveCourse(course1);
            Console.WriteLine("After removing paid course:");
            user.ListCourses();
        }

    }
    public class Course
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public Course(string name, string description)
        {
            Name = name;
            Description = description;
        }
        public virtual decimal GetPrice()
        {
            return 0;
        }
    }
    public class PaidCourse : Course
    {
        public decimal Price { get; set; }
        public PaidCourse(string name, string description, decimal price) : base(name, description)
        {
            Price = price;
        }
        public override decimal GetPrice() => Price;
    }
    public class FreeCourse : Course
    {
        public FreeCourse(string name, string description) : base(name, description)
        {
        }
        public override decimal GetPrice() => 0;
    }
    public class User
    {
        public string Name { get; set; }
        public string Email { get; set; }
        private Course[] courses;
        private int courseCount;

        public User(string name, string email, int capacity = 10)
        {
            Name = name;
            Email = email;
            courses = new Course[capacity];
            courseCount = 0;
        }
        public void AddCourse(Course course)
        {
            if (courseCount >= courses.Length)
            {
                Console.WriteLine("Course limit reached.");
                return;
            }
            courses[courseCount++] = course;
        }
        public void RemoveCourse(Course course)
        {
            for (int i = 0; i < courseCount; i++)
            {
                if (courses[i] == course)
                {
                    for (int j = i; j < courseCount - 1; j++)
                    {
                        courses[j] = courses[j + 1];
                    }

                    courses[courseCount - 1] = null;
                    courseCount--;
                    return;
                }
            }
        }
        public decimal GetTotalPrice()
        {
            decimal total = 0;
            for (int i = 0; i < courseCount; i++)
            {
                total += courses[i].GetPrice();
            }
            return total;
        }
        public void ListCourses()
        {
            Console.WriteLine($"{Name}'s Courses:");
            for (int i = 0; i < courseCount; i++)
            {
                Console.WriteLine($"- {courses[i].Name}: {courses[i].Description} (Price: {courses[i].GetPrice():C})");
            }
        }
    }

  }
