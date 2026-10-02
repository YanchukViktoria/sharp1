using System;
using System.Security.Cryptography.X509Certificates;

namespace HelloWorld
{
    class Program
    {
        static void Main(string[] args)
        {
            int a = int.Parse(Console.ReadLine());
            int b = int.Parse(Console.ReadLine());
            int c = int.Parse(Console.ReadLine());
            
            double l = Findper(a,b,c);
            double r = FindAr(a,b,c);
            double q = FindType(a,b,c);
        }

            public static double Findper(double a,double b,double c)
            {
                
                double per = a+b+c;
                System.Console.WriteLine(per);
                return per;
            }

            public static double FindAr(double a,double b,double c)
            {
                double p =(a+b+c)/2.0;
                double ger = Math.Sqrt(p * (p - a) * (p - b) * (p - c));
                System.Console.WriteLine(ger);
                return ger;
            }

            public static double FindType(double a,double b,double c)
            {
                if (a+b > c && a + c > b && b + c > a)
                {
                    if(a == b && b == c)
                    {
                        System.Console.WriteLine("Рівностороньь");
                    }else if(a == b || a == c || b == c)
                    {
                        System.Console.WriteLine("бедренорівний");
                    }else if(a * a + b * b == c * c || a * a + c * c == b * b || c * c + b * b == a * a)
                    {
                        System.Console.WriteLine("90");
                    }else if(a != b && a != c && b != c)
                    {
                        System.Console.WriteLine("никакой");
                    }
                    else
                    {
                        return 0;
                    }
                }else
                {
                    return 0;
                }
                return 0;
            }
    }
}
