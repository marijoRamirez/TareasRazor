using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TareasRazor.Pages
{
    public class programa2Model : PageModel
    {
        public string Resultado { get; set; }
        private readonly string Alfabeto = "ABCDEFGHIJKLMNOPQRSTUVXYZ";

        public void OnGet() { }

        public void OnPost(string Mensaje, int N, string Accion)
        {
            Mensaje = Mensaje.ToUpper();
            Resultado = "";
            int modN = N % 25;

            foreach (char c in Mensaje)
            {
                int index = Alfabeto.IndexOf(c);
                if (index != -1)
                {
                    int nuevoIndex;
                    if (Accion == "cifrar")
                        nuevoIndex = (index + modN) % 25;
                    else
                        nuevoIndex = (index - modN + 25) % 25;

                    Resultado += Alfabeto[nuevoIndex];
                }
                else
                {
                    Resultado += c; 
                }
            }
        }
    }
}