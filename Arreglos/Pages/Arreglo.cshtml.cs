using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Arreglos.Pages
{
    public class ArregloModel : PageModel
    {
        public List<int> Numeros { get; set; } = new();
        public List<int> NumerosOrdenados { get; set; } = new();
        public int Suma { get; set; }
        public double Promedio { get; set; }
        public List<int> Modas { get; set; } = new();
        public int FrecuenciaModa { get; set; }
        public double Mediana { get; set; }
        public string DetalleMediana { get; set; } = "";

 
        public void OnGet()
        {
            GenerarArreglo();
            CalcularEstadisticas();
        }

        private void GenerarArreglo()
        {
            Random rnd = new Random();
            for (int i = 0; i < 20; i++)
            {
                Numeros.Add(rnd.Next(0, 101)); 
            }
        }

        private void CalcularEstadisticas()
        {
            // --- Suma ---
            Suma = 0;
            foreach (int n in Numeros)
            {
                Suma += n;
            }

            // --- Promedio ---
            Promedio = (double)Suma / Numeros.Count;


            NumerosOrdenados = new List<int>(Numeros);
            for (int i = 0; i < NumerosOrdenados.Count - 1; i++)
            {
                for (int j = 0; j < NumerosOrdenados.Count - 1 - i; j++)
                {
                    if (NumerosOrdenados[j] > NumerosOrdenados[j + 1])
                    {
                        int temp = NumerosOrdenados[j];
                        NumerosOrdenados[j] = NumerosOrdenados[j + 1];
                        NumerosOrdenados[j + 1] = temp;
                    }
                }
            }

            // --- Mediana ---
            // Con 20 elementos (par), la mediana es el promedio de los elementos 9 y 10
            int pos1 = NumerosOrdenados[9];
            int pos2 = NumerosOrdenados[10];
            Mediana = (pos1 + pos2) / 2.0;
            DetalleMediana = $"({pos1} + {pos2}) / 2";

            // --- Moda ---
            // Contar frecuencia de cada número
            Dictionary<int, int> frecuencias = new Dictionary<int, int>();
            foreach (int n in Numeros)
            {
                if (frecuencias.ContainsKey(n))
                    frecuencias[n]++;
                else
                    frecuencias[n] = 1;
            }

            int maxFrecuencia = 0;
            foreach (int freq in frecuencias.Values)
            {
                if (freq > maxFrecuencia)
                    maxFrecuencia = freq;
            }

            FrecuenciaModa = maxFrecuencia;

            Modas = new List<int>();
            foreach (KeyValuePair<int, int> par in frecuencias)
            {
                if (par.Value == maxFrecuencia)
                    Modas.Add(par.Key);
            }
            Modas.Sort();
        }
    }
}
