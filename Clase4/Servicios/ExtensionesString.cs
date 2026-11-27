using System;
using System.Collections.Generic;
using System.Text;

namespace Clase4.Servicios
{
    public static class ExtensionesString
    {
        public static int ContarPalabras(this string texto)
        {
            return texto.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
        }
    }
}
