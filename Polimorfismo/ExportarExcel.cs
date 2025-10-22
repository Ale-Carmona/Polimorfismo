using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polimorfismo
{
    internal class ExportarExcel: Exportar
    {
        public ExportarExcel(string nombreArchivos, string contenido) : base(nombreArchivos, contenido)
        {
        }
        public override void MetodoExportar()
        {
            string ruta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                $"{NombreArchivos}.xls");

            File.WriteAllText(ruta, Contenido);
            Console.WriteLine($"archvi exportado como excel en {ruta}");
        }
    }
}
