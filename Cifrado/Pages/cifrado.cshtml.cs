using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;

namespace Cifrado.Pages
{
    public class cifradoModel : PageModel
    {
        // Propiedades del formulario
        [BindProperty]
        public string Mensaje { get; set; } = "";

        [BindProperty]
        public int Desplazamiento { get; set; } = 3;

        [BindProperty]
        public string Operacion { get; set; } = "Codificar";

        // Propiedades de resultado
        public string Resultado { get; set; } = "";
        public bool Procesado { get; set; } = false;
        public string MensajeError { get; set; } = "";

        // Alfabeto latino de 25 letras (sin la W)
        private const string Alfabeto = "ABCDEFGHIJKLMNOPQRSTUVXYZ";
        private const int TamañoAlfabeto = 25;

        public void OnGet() { }

        public void OnPost()
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(Mensaje))
            {
                MensajeError = "Por favor ingresa un mensaje.";
                return;
            }
            if (Desplazamiento <= 0)
            {
                MensajeError = "El desplazamiento debe ser un número positivo.";
                return;
            }

            // Según operación codifica o decodifica
            if (Operacion == "Codificar")
            {
                Resultado = AplicarCifrado(Mensaje.ToUpper(), Desplazamiento);
            }
            else
            {
                // Para decodificar se resta el desplazamiento (equivale a girar al revés)
                Resultado = AplicarCifrado(Mensaje.ToUpper(), TamañoAlfabeto - (Desplazamiento % TamañoAlfabeto));
            }

            Procesado = true;
        }

        // Método que aplica el cifrado César
        private string AplicarCifrado(string texto, int desplazamiento)
        {
            StringBuilder sb = new StringBuilder();

            foreach (char c in texto)
            {
                int posicion = Alfabeto.IndexOf(c);

                if (posicion >= 0)
                {
                    // Calcula nueva posición con rotación circular
                    int nuevaPosicion = (posicion + desplazamiento) % TamañoAlfabeto;
                    sb.Append(Alfabeto[nuevaPosicion]);
                }
                else
                {
                    // Espacios y caracteres no alfabéticos se conservan igual
                    sb.Append(c);
                }
            }

            return sb.ToString();
        }
    }
}
