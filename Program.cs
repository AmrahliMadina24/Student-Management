using Student_Management;
using System.Reflection.Metadata.Ecma335;
//Tələbələrin saxlandığı array 
Student[] students = new Student[0];
// 5-ci seçimdən çıxışı verənə qədər proqram işləyəcək 
while (true)
{   // İstifadəçiyə seçim menyusu göstəririk 
    Console.WriteLine("Student Management");
    Console.WriteLine("1. Yeni tələbə əlavə et");
    Console.WriteLine("2.Tələbəni sil");
    Console.WriteLine("3.Tələbəyə qiymət əlavə et");
    Console.WriteLine("4.BütÜn tələbələri göstər");
    Console.WriteLine("5.Çıxış");
    Console.Write("Seçim");
    //Stringi oxuyub integer tipinə çevirir 
    string choiceInput = Console.ReadLine();
    int choice = Convert.ToInt32(choiceInput);
    Console.WriteLine();
    switch (choice)
    {
        case 1:
            // Yeni tələbə üçün məlumatlar istənir 
            Console.Write("ID-ni daxil et: ");
            int id = Convert.ToInt32(Console.ReadLine());
            Console.Write("Adı daxil et: ");
            string name = Console.ReadLine();
            Console.Write("Soyad daxil et: ");
            string surname = Console.ReadLine();

            //Arrayə əlavə edirik
            Student newStudent = new Student(id, name, surname);

            Student[] newArr = new Student[students.Length + 1];
            for (int i = 0; i < students.Length; i++)
            {
                newArr[i] = students[i];
            }
            newArr[newArr.Length - 1] = newStudent;
            students = newArr;
            Console.WriteLine("Yeni tələbə əlavə edildi.");
            break;
        //Tələbəni silir
        case 2:
            Console.WriteLine("Silinəcək İd-i daxil edin");
            int deleteId = Convert.ToInt32(Console.ReadLine());
            //İd axtarır
            int number = -1;
            for (int i = 0; i < students.Length; i++)
            {
                if (students[i].Id == deleteId)
                {
                    number = i;
                    break;
                }
            }
            if (number == -1)
            {
                Console.WriteLine("Belə tələbə mövcud deyil.");
                break;
            }
            //Yeni array yaradılır
            Student[] smallArr = new Student[students.Length - 1];
            int k = 0;
            for (int i = 0; i < students.Length; i++) {
                if (i != number)
                {
                    smallArr[k] = students[i];
                    k++;
                }
            }
            students = smallArr;
            Console.WriteLine("Silindi");
            break;
        case 3:
            //Tələbəyə yeni qiymət əlavə etmək üçün 
            {

                Console.WriteLine("Qitmət yazılacaq tələbənin İd-ni daxil et: ");
                int addId = Convert.ToInt32(Console.ReadLine());

                Student found = null;
                for (int i = 0; i < students.Length; i++)
                {
                    if (students[i].Id == addId)
                    {
                        found = students[i];
                        break;
                    }
                    //Əgər tapılmsa
                    if (found == null)
                    {
                        Console.WriteLine("Tələbə mövcud deyil");
                    }
                    //Bu hissədə əgər tapılıbsa
                    else
                    {
                        Console.Write("Əlavə olunacaq qiymət: ");
                        int grade = Convert.ToInt32(Console.ReadLine());
                        found.AddGrade(grade);
                        Console.WriteLine("Qiymət lavə edildi.");
                    }
                }
                break;
            }
                
        case 4:
            // Bütün tələbələri göstərməyə
            if (students.Length == 0)
                    {
                        Console.WriteLine("tələbə yoxdur.");
                    }
                    else
                    {
                        Console.WriteLine("Tələbələrin siyahısı: ");
                        for ( int i = 0; i < students.Length; i++)
                        {
                            students[i].ShowInfo();

                        }
                    }
                    break;
                case 5:
            //Şıxı. hissəsi
            Console.WriteLine("Çıxış ");
                    return;
                default:
                    Console.WriteLine("Yanlış seçim");
                    break;

                }
            }
      
    
