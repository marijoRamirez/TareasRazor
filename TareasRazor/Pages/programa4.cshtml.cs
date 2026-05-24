using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Linq;

namespace TareasRazor.Pages
{
    public class programa4Model : PageModel
    {
        public int[] Numeros { get; set; }
        public int[] NumerosOrdenados { get; set; }
        public int Suma { get; set; }
        public double Promedio { get; set; }
        public List<int> Modas { get; set; }
        public double Mediana { get; set; }

        public void OnGet()
        {
            Random rnd = new Random();
            Numeros = new int[20];
            for (int i = 0; i < 20; i++)
            {
                Numeros[i] = rnd.Next(0, 101);
            }

            Suma = Numeros.Sum();
            Promedio = Numeros.Average();

            var grupos = Numeros.GroupBy(n => n);
            int maxFrecuencia = grupos.Max(g => g.Count());
            if (maxFrecuencia > 1)
            {
                Modas = grupos.Where(g => g.Count() == maxFrecuencia).Select(g => g.Key).ToList();
            }
            else
            {
                Modas = new List<int>();
            }

            NumerosOrdenados = (int[])Numeros.Clone();
            Array.Sort(NumerosOrdenados);
            Mediana = (NumerosOrdenados[9] + NumerosOrdenados[10]) / 2.0;
        }
    }
}