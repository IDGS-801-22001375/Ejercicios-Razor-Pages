using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IMC.Pages
{
    public class ImcModel : PageModel
    {
        [BindProperty]
        public double Peso { get; set; }

        [BindProperty]
        public double Altura { get; set; }

        public double Imc { get; set; }
        public string Clasificacion { get; set; } = "";
        public bool Calculado { get; set; } = false;
        public string MensajeError { get; set; } = "";

 
        public void OnGet()
        {
        }

        public void OnPost()
        {
            if (Peso <= 0)
            {
                MensajeError = "El peso debe ser mayor a cero.";
                return;
            }
            if (Altura <= 0)
            {
                MensajeError = "La altura debe ser mayor a cero.";
                return;
            }

            // Fórmula IMC = peso / (altura^2)
            Imc = Peso / (Altura * Altura);

            if (Imc < 18)
            {
                Clasificacion = "Peso Bajo";
            }
            else if (Imc < 25)
            {
                Clasificacion = "Peso Normal";
            }
            else if (Imc < 27)
            {
                Clasificacion = "Sobre Peso";
            }
            else if (Imc < 30)
            {
                Clasificacion = "Obesidad Grado I";
            }
            else if (Imc < 40)
            {
                Clasificacion = "Obesidad Grado II";
            }
            else
            {
                Clasificacion = "Obesidad Grado III";
            }

            Calculado = true;
        }
    }
}
