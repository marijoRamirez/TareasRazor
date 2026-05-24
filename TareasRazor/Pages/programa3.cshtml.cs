using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;

namespace TareasRazor.Pages
{
    public class programa3Model : PageModel
    {
        public double Resultado { get; set; }
        public bool Mostrado { get; set; }

        public void OnGet() { }

        public void OnPost(double A, double X, double B, double Y, int N)
        {
            Resultado = 0;
            double term1 = A * X;
            double term2 = B * Y;

            for (int k = 0; k <= N; k++)
            {
                double combinacion = Factorial(N) / (Factorial(k) * Factorial(N - k));
                Resultado += combinacion * Math.Pow(term1, N - k) * Math.Pow(term2, k);
            }
            Mostrado = true;
        }

        private double Factorial(int num)
        {
            if (num <= 1) return 1;
            double result = 1;
            for (int i = 2; i <= num; i++) result *= i;
            return result;
        }
    }
}