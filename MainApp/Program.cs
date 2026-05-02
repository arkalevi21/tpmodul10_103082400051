using System;
using AljabarLibraries; // Memanggil library yang dibuat

class Program
{
    static void Main(string[] args)
    {
        // Test AkarPersamaanKuadrat (Persamaan: x^2 - 3x - 10 = 0)
        double[] inputAkar = { 1, -3, -10 };
        double[] hasilAkar = Aljabar.AkarPersamaanKuadrat(inputAkar);
        Console.WriteLine("Output Akar: {" + hasilAkar[0] + ", " + hasilAkar[1] + "}");

        // Test HasilKuadrat (Persamaan: 2x - 3)
        double[] inputKuadrat = { 2, -3 };
        double[] hasilKuadrat = Aljabar.HasilKuadrat(inputKuadrat);
        Console.WriteLine("Output Kuadrat: {" + hasilKuadrat[0] + ", " + hasilKuadrat[1] + ", " + hasilKuadrat[2] + "}");
    }
}