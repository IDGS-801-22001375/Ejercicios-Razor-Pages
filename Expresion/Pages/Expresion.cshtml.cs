using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;

namespace Expresion.Pages
{
    public class TerminoBinomio
    {
        public int K { get; set; }
        public long Combinatorio { get; set; }
        public double PotenciaAX { get; set; }
        public double PotenciaBY { get; set; }
        public double Valor { get; set; }
    }

    public class ExpresionModel : PageModel
    {
        [BindProperty] public double ValA { get; set; }
        [BindProperty] public double ValB { get; set; }
        [BindProperty] public double ValX { get; set; }
        [BindProperty] public double ValY { get; set; }
        [BindProperty] public int ValN { get; set; }

        public List<TerminoBinomio> Terminos { get; set; } = new();
        public string ExpresionTexto { get; set; } = "";
        public double ResultadoTotal { get; set; }
        public bool Calculado { get; set; } = false;
        public string MensajeError { get; set; } = "";

        public void OnGet() { }

        public void OnPost()
        {
            if (ValN < 0)
            {
                MensajeError = "El exponente n no puede ser negativo.";
                return;
            }
            if (ValN > 15)
            {
                MensajeError = "Por razones de tamaño, n no puede ser mayor a 15.";
                return;
            }

            double total = 0;
            StringBuilder expresion = new StringBuilder();
            bool primero = true;

            for (int k = 0; k <= ValN; k++)
            {
                // Cálculo del número combinatorio C(n,k)
                long comb = Combinatorio(ValN, k);

                double potenciaAX = Math.Pow(ValA * ValX, ValN - k);
                double potenciaBY = Math.Pow(ValB * ValY, k);
                double valorTermino = comb * potenciaAX * potenciaBY;

                total += valorTermino;

                // Agregar al objeto de tabla
                Terminos.Add(new TerminoBinomio
                {
                    K = k,
                    Combinatorio = comb,
                    PotenciaAX = potenciaAX,
                    PotenciaBY = potenciaBY,
                    Valor = valorTermino
                });

                if (!primero)
                {
                    expresion.Append(valorTermino >= 0 ? " + " : " ");
                }
                expresion.Append($"C({ValN},{k})·({ValA}x)^{ValN - k}·({ValB}y)^{k}");
                primero = false;
            }

            ExpresionTexto = expresion.ToString();
            ResultadoTotal = total;
            Calculado = true;
        }

        private long Combinatorio(int n, int k)
        {
            if (k == 0 || k == n) return 1;
            if (k > n) return 0;

            if (k > n - k) k = n - k;

            long resultado = 1;
            for (int i = 0; i < k; i++)
            {
                resultado *= (n - i);
                resultado /= (i + 1);
            }
            return resultado;
        }
    }
}
