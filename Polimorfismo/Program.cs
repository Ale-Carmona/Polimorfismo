using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polimorfismo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Escribe el contenido del archivo: ");
            string contenido = Console.ReadLine();

            Console.Write("Escribe el nombre del archivo: ");
            string nombreArchivos = Console.ReadLine();

            Console.WriteLine("Selecciona una exportación:");
            Console.WriteLine("1. Exportar como txt");
            Console.WriteLine("2. Exportar como excel");
            Console.Write("Opción: ");
            string opcion = Console.ReadLine();

            Exportar exportar = null;

            switch (opcion)
            {
                case "1":
                    exportar = new Exportar(nombreArchivos, contenido);
                    break;

                case "2":
                    exportar = new ExportarExcel(nombreArchivos, contenido);
                    break;

                default:
                    Console.WriteLine("Opción no válida");
                    break;
            }

            if (exportar != null)
            {
                exportar.MetodoExportar();
            }

            Console.WriteLine("Presiona una tecla para salir...");
            Console.ReadKey();
        }
    }
}
