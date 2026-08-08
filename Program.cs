


using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.X86;

namespace My_First_Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region string / stringBuilder timer

            //var watch1 = Stopwatch.StartNew();
            //string result1 = "";
            //for (int i = 0; i < 10000; i++)
            //{
            //    result1 += "a";
            //}
            //watch1.Stop();
            //Console.WriteLine(watch1);


            //var watch2 = Stopwatch.StartNew();
            //StringBuilder result2 = new StringBuilder();
            //for (int i = 0; i < 10000; i++)
            //{
            //    result2.Append("a");
            //}
            //watch2.Stop();
            //Console.WriteLine(watch2);

            #endregion


            #region string formating
            //string name = "Ashraf";
            //int age = 20;
            //double salary = 45000;

            // 1
            //concatenation
            //string result = name +" "+ age +" "+ salary;
            //Console.WriteLine(result);
            //=========================================================================
            // 2
            //interpolation 
            //string result = $"name : {name} ; age : {age}; salary : {salary} ";
            //Console.WriteLine(result);
            //=========================================================================
            // 3
            //Composite format
            //string result = string.Format("name:{0} , age : {1}, salary: {2} , ", name, age, salary);
            //Console.WriteLine(result);
            //=========================================================================
            // 4
            //console.writeline()
            //Console.WriteLine("name: {0}, age: {1},salary: {2}", name , age ,salary );
            #endregion


            #region Control Statements

            #region condetion Statement

            #region if else
            //int x = 770;
            //if(x == 50)
            //{
            //    Console.WriteLine("x= 50");
            //}
            //else if(x > 50)
            //{
            //    Console.WriteLine("x > 50");
            //}
            //else
            //{
            //    Console.WriteLine("0000");
            //}

            #endregion

            #region switch case
            //int day = 3 ;
            //switch (day)
            //{
            //    case 1:
            //        Console.WriteLine("saturday");
            //        break;
            //    case 2:
            //        Console.WriteLine("sunday");
            //        break;
            //    case 3: Console.WriteLine("monday");
            //        break;
            //    default:
            //        Console.WriteLine("unknown");
            //        break;
            //}
            #endregion

            #region switch expression
            //int month = 12;
            //string season = month switch
            //{
            //    12 or 1 or 2 => "winter",
            //    3 or 4 or 5 => "spring",
            //    6 or 7 or 8 => "summer",
            //    9 or 10 or 11 => "Autumn",
            //    _ => "unknown",
            //};
            //Console.WriteLine(season);
            #endregion
            #endregion


            #endregion

            #region ternary operetor
            //int num1 = 22;
            //int num2 = 49;
            //int max;
            ////======================
            //max = num1 > num2 ? num1 : num2;
            //Console.WriteLine(max);
            //======================
            //if (num1 > num2)
            //{
            //    max = num1;

            //}
            //else
            //{
            //    max = num2;
            //}


            //int scour = 85;
            //string grade = scour >= 90 ? "A " : scour >= 80 ? " B" : scour >= 70 ? "C" : "f";
            //Console.WriteLine(grade);
            #endregion

            #region loop


            #region FOR 
            //int numper = 5, sum = 0;

            //for(int i = 0; i< numper; i++)
            //{
            //    sum = sum + i;

            //    Console.WriteLine(sum);
            //}

            //int num = 10, sum = 0;

            //for(int i = 0; i < num; i++)
            //{
            //    sum += i;
            //    Console.WriteLine(sum);
            //}
            //Console.WriteLine($"sum = {sum}");
            #endregion

            #region d0-while
            //int age;
            //bool flage;


            //do
            //{
            //    Console.Write("Enter age : ");
            //    flage = int.TryParse(Console.ReadLine(), out age);

            //}
            //while (!flage);

            //Console.WriteLine($"Age : {age}");



            //int nember;
            //bool flag;

            //do
            //{
            //    Console.Write("inter Even NUmber : ");
            //    flag = int.TryParse(Console.ReadLine(), out nember);
            //}
            //while (!flag || nember % 2 == 1);
            //Console.WriteLine($"nember : {nember}");
            #endregion

            #endregion


            #region Q1
            //(a)Explain 

            //1.string is immutable.
            //2.evry concatenation creat a new object and delete object old
            //3.This increases memory usage and GC activity, reducing performance.

            //(b) using StringBuilder


            //StringBuilder productlist = new StringBuilder();
            //for (int i = 1; i <= 5000; i++)
            //{
            //    productlist.AppendLine("PROD-" + i + ".");

            //}
            //Console.WriteLine(productlist);

            //(C)
            //var watch1 = new Stopwatch();
            //watch1.Start();
            //String product="";
            //for (int i = 1; i <= 5000; i++)
            //{
            //    product += "PROD-" + i + "\n";

            //}
            //watch1.Stop();
            //Console.Write("stop watch string : ");
            //Console.WriteLine(watch1);

            ////================================

            //var watch2 = new Stopwatch();
            //watch2.Start();
            //StringBuilder product1 = new StringBuilder();
            //for (int i = 1; i <= 5000; i++)
            //{
            //    product1.AppendLine("PROD-" + i + ".") ;

            //}
            //watch2.Stop();
            //Console.Write("stop watch stringBilder : ");
            //Console.WriteLine(watch2);
            #endregion


            #region Q2
            //int age, day;
            //string student = "";
            //double price = 0;
            //double discount = 0;


            //Console.Write(" enter your age : ");
            //age = int.Parse(Console.ReadLine());

            //do
            //{
            //    Console.Write(" enter day : ");
            //    day = int.Parse(Console.ReadLine());
            //}
            //while (day > 7);


            //do
            //{
            //    Console.Write(" Have a Student ID? (yes/no): ");
            //    student = Console.ReadLine().ToLower();
            //}
            //while (student != "yes" && student != "no");






            //if (age < 5)
            //{
            //    price = 0;
            //    Console.WriteLine(" \n Price Ticket free ");
            //}
            //else if (age >= 5 && age <= 12)
            //{
            //    price = 30;
            //    Console.WriteLine($" \n Price Ticket ={price}LE");
            //}
            //else if (age > 12 && age <= 59)
            //{
            //    price = 50;
            //    Console.WriteLine($" \n Price Ticket ={price}LE");
            //}
            //else if (age > 59 && age < 99)
            //{
            //    price = 25;
            //    Console.WriteLine($" \n Price Ticket ={price}LE");
            //}


            //if (day == 6 || day == 7)
            //{
            //    price += 10;
            //    Console.WriteLine($" Weekend Surcharge {day} + 10LE: {price}LE");
            //}

            //if(student == "yes")
            //{
            //    discount = price * 0.2;
            //    price -= discount;
            //    Console.WriteLine($" Student Discount: {discount} LE");
            //    Console.WriteLine($" Student price after Discount : {price} LE");
            //}
            #endregion


            #region Q3


            #region switch
            //string fileExtension = ".pdf";
            //string fileTaype;

            //switch(fileExtension )
            //{
            //    case ".pdf":
            //        fileTaype = "PDF.Document";
            //        break;

            //    case ".docx":
            //    case ".doc":
            //        fileTaype = "word.Document";
            //        break;

            //    case ".xlsx":
            //    case ".xls":
            //        fileTaype = "Excel.Spreadsheet";
            //        break;

            //    case ".jpg":
            //    case ".png":
            //    case ".gif":
            //        fileTaype = "image.file";
            //        break;

            //    default:
            //        fileTaype = "Unknown File Type";
            //        break;


            //}
            //Console.WriteLine(fileTaype);
            #endregion

            #region switch expression
            //string fileExtension = ".pdf";
            //string fileTaype = fileExtension switch
            //{
            //    ".pdf" => "PDF.Document",
            //    ".docx" or ".doc" => "word.Document",
            //    ".xls" or ".xlsx" => "Excel.Spreadsheet",
            //    ".jpg" or ".png" or ".gif" => "image.file",
            //    _ => "Unknown File Type"

            //};
            //Console.WriteLine(fileTaype);

            #endregion
            #endregion

            #region Q4
            //int temperature = 34;

            //string weatherAdvice =
            //    temperature < 0 ? " freewing! Stay indoors" :
            //    temperature < 15 ? "clode wear a jacket" :
            //    temperature < 25 ? "Pleasent Weather" :
            //    temperature < 35 ? "Warm.stay hydrated" :
            //    "Hot! Avoid sun Exposure";

            //Console.WriteLine(weatherAdvice);

            //=================================================================

            //The ternary operator is more readable for simple conditions.
            //For multiple or complex conditions, if-else is more readable.

            //The ternary operator is more readable only for simple conditions because it is shorter and cleaner.For multiple or complex conditions,
            //if-else is easier to read and maintain.I use the ternary operator for simple decisions and if-else for complex logic.


            #endregion

            #region Q5

            //string password;
            //int attempts = 0;

            //do
            //{
            //    attempts++;

            //    Console.Write("Enter Password: ");
            //    password = Console.ReadLine();

            //    bool hasUpper = false;
            //    bool hasDigit = false;
            //    bool hasSpace = false;

            //    // Check each character
            //    foreach (char c in password)
            //    {
            //        if (char.IsUpper(c))
            //            hasUpper = true;

            //        if (char.IsDigit(c))
            //            hasDigit = true;

            //        if (char.IsWhiteSpace(c))
            //            hasSpace = true;
            //    }

            //    bool isValid = true;

            //    if (password.Length < 8)
            //    {
            //        Console.WriteLine("- Password must be at least 8 characters.");
            //        isValid = false;
            //    }

            //    if (!hasUpper)
            //    {
            //        Console.WriteLine("- Password must contain at least one uppercase letter.");
            //        isValid = false;
            //    }

            //    if (!hasDigit)
            //    {
            //        Console.WriteLine("- Password must contain at least one digit.");
            //        isValid = false;
            //    }

            //    if (hasSpace)
            //    {
            //        Console.WriteLine("- Password must not contain spaces.");
            //        isValid = false;
            //    }

            //    if (isValid)
            //    {
            //        Console.WriteLine("Password accepted!");
            //        break;
            //    }

            //    if (attempts < 5)
            //    {
            //        Console.WriteLine($"Attempts remaining: {5 - attempts}");
            //    }

            //} while (attempts < 5);

            //if (attempts == 5)
            //{
            //    Console.WriteLine("Account locked");
            //}
            #endregion

            #region Q6
            int[] scores = { 85, 42, 91, 67, 55, 78, 39, 88, 72, 95, 60, 48 };
             
            int sum = 0;
            int count = 0;

            int grageA = 0;
            int grageB = 0;
            int grageC = 0;
            int grageD = 0;
            int grageF = 0;

            Console.WriteLine("Failing Scores (Below 50):");
            foreach (int score in scores)
            {
                // (a) Display failing scores
                if (score < 50)
                {
                    Console.WriteLine( score );
                }

            }

            Console.WriteLine("\nfirst score above 90 and stop searching");
            foreach (var score in scores)
            {
                
            if (score > 90)
                {
                    Console.WriteLine( score );
                    break;
                }
            }
            Console.WriteLine("\nclass average");
            foreach (var score in scores)
            {
                if (score > 40)
                {
                    sum = sum + score;
                    count++;
                }

                if (score>= 90 && score<=100)
                    grageA++;
                else if(score>=80)
                    grageB++;
                else if(score>=70)
                    grageC++;
                else if(score>=60)
                    grageD++;
                else 
                    grageF++;
                

            }

            double Avrage = (double)sum / count;
            Console.WriteLine(Avrage);

            Console.WriteLine("===count grade===");


            Console.WriteLine($"count grageA : {grageA}");
            Console.WriteLine($"count grageB : {grageB}");
            Console.WriteLine($"count grageC : {grageC}");
            Console.WriteLine($"count grageD : {grageD}");
            Console.WriteLine($"count grageF : {grageF}");


            Console.WriteLine("الحمداللله اخيرا خلصت");
            #endregion
             


        }
    }
}

