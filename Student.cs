using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_Management
{    //hər bir tələbənin məlumatlarını və davranışlarını burda əks eləyəcəyik
   
    public class Student
    {    //Məlumatlarını saxlayan Propertylər
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public int[] Grades { get; set; } = new int[0];

        // Yeni tələbə yaradanda ilk dəyərləri təyin edir.
        public Student(int ıd, string name, string surname)
        {
            Id = ıd;
            Name = name;
            Surname = surname;
            Grades = new int[0];
        }
        //Məlumatları ekrana çıxaran method
        public void ShowInfo()
        {
            Console.WriteLine($"Tələbənin İd-si : {Id}, Adı : {Name},Soyadı : {Surname}, Ortalama balı : {GetAverage()}");
        }
        // Əgər qiymət verilməyibsə 0 qaytarır,digər haldada for döngüsündə bütün qiymətləri hesablayıb uzunluğuna bölür orta qiyməti qaytarır
        public double GetAverage()
        {
            if (Grades.Length == 0)
            {
                return 0;
            }
            double sum = 0;
            for (int i = 0; i < Grades.Length; i++)
            {
                sum += Grades[i];
            }
            return (double)sum / Grades.Length;
        }
            
         //Arrayi bu method ilə böyütmüş oluruq 
        public void AddGrade(int grade)
        {
            int[] newGrades = new int[Grades.Length + 1];

            for (int i = 0; i < Grades.Length; i++)
            {
                newGrades[i] = Grades[i];
            }
            newGrades[newGrades.Length - 1] = grade;
            Grades = newGrades;
        }

    }


}

