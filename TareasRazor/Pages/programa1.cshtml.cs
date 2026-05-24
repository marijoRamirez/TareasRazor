using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TareasRazor.Pages
{
    public class programa1Model : PageModel
    {
        public double IMC { get; set; }
        public string Clasificacion { get; set; }
        public string ImagenURL { get; set; }

        public void OnGet() { }

        public void OnPost(double Peso, double Altura)
        {
            if (Altura > 0)
            {
                IMC = Peso / (Altura * Altura);

                if (IMC < 18)
                {
                    Clasificacion = "Peso Bajo";
                    ImagenURL = "bajo.jpg"; // Agrega tu imagen en wwwroot/images
                }
                else if (IMC >= 18 && IMC < 25)
                {
                    Clasificacion = "Peso Normal";
                    ImagenURL = "normal.jpg";
                }
                else if (IMC >= 25 && IMC < 27)
                {
                    Clasificacion = "Sobre peso";
                    ImagenURL = "sobrepeso.jpg";
                }
                else if (IMC >= 27 && IMC < 30)
                {
                    Clasificacion = "Obesidad grado I";
                    ImagenURL = "obesidad1.jpg";
                }
                else if (IMC >= 30 && IMC < 40)
                {
                    Clasificacion = "Obesidad grado II";
                    ImagenURL = "obesidad2.jpg";
                }
                else
                {
                    Clasificacion = "Obesidad grado III";
                    ImagenURL = "obesidad3.jpg";
                }
            }
        }
    }
}