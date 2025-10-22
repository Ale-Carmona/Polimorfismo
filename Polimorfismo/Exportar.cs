using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polimorfismo
{
    internal class Exportar
    {
        public Exportar(string nombreArchivos, string contenido)
        {
            NombreArchivos = nombreArchivos;
            Contenido = contenido;
        }

        public string NombreArchivos { get; set; }
        public string Contenido { get; set; }


        public virtual void MetodoExportar()
        {
            string ruta=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), 
                $"{NombreArchivos}.txt");

            File.WriteAllText(ruta, Contenido);
            Console.WriteLine($"archivo exportado como txt en {ruta}");
        }
    }
}
