using System;

namespace AljabarLibraries 
{
    public class Aljabar
    {
        // Mencari akar persamaan kuadrat
        public static double[] AkarPersamaanKuadrat(double[] persamaan)
        {
            // Input {a, b, c}
            double a = persamaan[0];
            double b = persamaan[1];
            double c = persamaan[2];

            // Rumus D = b^2 - 4ac
            double diskriminan = Math.Pow(b, 2) - (4 * a * c);
            
            // Rumus ABC: (-b +- sqrt(D)) / 2a
            double x1 = (-b + Math.Sqrt(diskriminan)) / (2 * a);
            double x2 = (-b - Math.Sqrt(diskriminan)) / (2 * a);

            return new double[] { x1, x2 };
        }

        // Hasil kuadrat dari (ax + b)
        public static double[] HasilKuadrat(double[] persamaan)
        {
            // Input {a, b}
            double a = persamaan[0];
            double b = persamaan[1];

            // Hasil: a^2x^2 + 2abx + b^2
            double a2 = Math.Pow(a, 2);
            double duaAb = 2 * a * b;
            double b2 = Math.Pow(b, 2);

            return new double[] { a2, duaAb, b2 };
        }
    }
}