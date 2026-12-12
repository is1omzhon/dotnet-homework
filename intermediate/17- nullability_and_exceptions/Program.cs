using System.Collections;
using System.Security.Cryptography;
using nullability.Models;

// Console.WriteLine("TASK 1!");

// string? nickname = null; 
// if(nickname == null)
// {
//     Console.WriteLine("Mehmon");
// }

// Console.WriteLine("-------------------------------------");
// Console.WriteLine("TASK 2!");

// Student? student = null;
// Console.WriteLine(student?.Name ?? "Talaba topilmadi");

// var student1 = new Student();
// student1.Name = "Ali";
// Console.WriteLine($"Name: {student1.Name}"); 


// Console.WriteLine("-------------------------------------");
// Console.WriteLine("TASK 3!");

// Console.Write("Yoshni kiriting: ");
// string? input = Console.ReadLine();

// if(int.TryParse(input, out int age))
//     Console.WriteLine($"Age : {age}");
// else
//     Console.WriteLine("Age raqam emas!");


// Console.WriteLine("-------------------------------------");
// Console.WriteLine("TASK 4!");

// int? age = 20;

// if (age.HasValue)
//     Console.WriteLine(age.Value);
// else
//     Console.WriteLine(18);

// Console.WriteLine("-------------------------------------");
// Console.WriteLine("TASK 5!");

// try
// {
//     int number = int.Parse("salom");
//     Console.WriteLine(number);
// }
// catch(FormatException exception)
// {
//     Console.WriteLine($"Notugri son formati: {exception.Message}");
// }

// Console.WriteLine("-------------------------------------");
// Console.WriteLine("TASK 6!");

// try
// {
//     int result = DivideZero(10, 2);
//     Console.WriteLine($"1 chi natija: {result}");
// }
// catch (DivideByZeroException)
// {
//     Console.WriteLine("Nolga bulib bulmedi!");
// }

// Console.WriteLine("2chi tekshiruv");
// try
// {

//     int result2 = DivideZero(10, 0);
//     Console.WriteLine($"2 chi natija: {result2}");
// }
// catch (DivideByZeroException)
// {
//     Console.WriteLine("Nolga bulib bulmedi!");
// }

// static int DivideZero(int a, int b)
// {
//     if(b == 0)
//     {
//         throw new DivideByZeroException("b - 0 bulish mumkin emas!");
//     }

//     return a / b;
// }

// Console.WriteLine("-------------------------------------");
// Console.WriteLine("TASK 7");

// try
// {
//     Console.Write("Num 1 : ");
//     string? input1 = Console.ReadLine();
//     int num1 = int.Parse(input1);

//     Console.Write("Num 2 : ");
//     string? input2 = Console.ReadLine();
//     int num2 = int.Parse(input2);

//     int result = num1 / num2;
//     Console.WriteLine($"Natija : {result}");
// }
// catch (FormatException)
// {
//     Console.WriteLine("Notugri format");
// }
// catch (DivideByZeroException)
// {
//     Console.WriteLine("nolga bulib bumeydi!");
// }
// catch(Exception ex)
// {
//     Console.WriteLine(ex.Message);
// }

// Console.WriteLine("-------------------------------------");
// Console.WriteLine("TASK 8");

// try
// {
//     SetAge(-1);
//     Console.WriteLine("Age tugri kiritilingan!"); 
// }
// catch(Exception ex)
// {
//     Console.WriteLine(ex.Message);
// }

// try
// {
//     SetName("");
//     Console.WriteLine("Nom tugri kiritilingan!");
// }
// catch(Exception ex)
// {
//     Console.WriteLine(ex.Message);
// }

// static void SetAge(int age)
// {
//     if(age < 0)
//         throw new ArgumentOutOfRangeException(nameof(age), "Yosh manfiy bulishi mumkin emas!");
// }

// static void SetName(string? name)
// {
//     if(name == null)
//         throw new ArgumentNullException(nameof(name), "Nom nulga teng");
    
//     Console.WriteLine($"Nom: {name.Trim()}");
// }


// Console.WriteLine("-------------------------------------");
// Console.WriteLine("TASK 9");

// try
// {
//     SetGrade(85);
//     SetGrade(135);
// }
// catch(Exception ex)
// {
//     Console.WriteLine(ex.Message);
// }

// static void SetGrade(int grade)
// {
//     if(grade < 0 || grade > 100)
//     {
//         throw new InvalidGradeException($"{nameof(grade)} -Grade rangedan tawqarida");
//     }   

//     Console.WriteLine($"Baho saqlandi: {grade}");
// }

// public class InvalidGradeException : Exception
// {
//     public InvalidGradeException()
//     {
//     }

//     public InvalidGradeException(string message) : base(message){}

//     public InvalidGradeException( string message, Exception innerException): base(message, innerException) {}
// }

// Console.WriteLine("-------------------------------------");
// Console.WriteLine("TASK 10");

// price bo‘lmasa uning o‘rniga 100_000m ni chiqaring;
// couponCode bo‘lmasa "Kupon yo‘q" natijasini chiqaring;
// price = 250_000m va couponCode = "SUMMER" qilib natijalarni chiqaring;
// ?. operatorini ishlatib, faqat mavjud objectning propertyini ko‘rsating.
// Natijada ?? operatori null uchun zaxira qiymat berishini ko‘rsatish yetarli. Shaxsiy custom exception propertylari qo‘shmang.


Console.WriteLine("-------------------------------------");
Console.WriteLine("TASK 10");

decimal? price = null;
decimal displayPrice = price ?? 100_000m;
Console.WriteLine($"Narx: {displayPrice}");

string? couponCode = null;
string displayCoupon = couponCode ?? "Kupon yo'q";
Console.WriteLine($"Kupon: {displayCoupon}");

price = 250_000m;
decimal displayPrice2 = price ?? 100_000m;
Console.WriteLine($"Narx: {displayPrice2}");

couponCode = "SUMMER";
string displayCoupon2 = couponCode ?? "Kupon yo'q";
Console.WriteLine($"Kupon: {displayCoupon2}");

Student? student = null;
string? studentName = student?.Name;
Console.WriteLine($"Student ismi: {studentName ?? "Talaba topilmadi"}");

student = new Student { Name = "Ali" };
string? studentName2 = student?.Name;
Console.WriteLine($"Student ismi: {studentName2 ?? "Talaba topilmadi"}");


