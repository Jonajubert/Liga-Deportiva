using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using LigaDeportiva.Logica;

namespace LigaDeportiva.App
{
    internal static class Program
    {
        // ACÁ CREAMOS EL CEREBRO GLOBAL AL ARRANQUE
        public static GestorLiga GestorGlobal = new GestorLiga();

        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 3. Se dibuja la pantalla principal pasándole el control
            Application.Run(new Form1());
        }
    }
}
