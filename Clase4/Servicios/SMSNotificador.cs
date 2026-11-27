using Clase4.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Clase4.Servicios
{
    public class SMSNotificador : INotificaciones<int>
    {
        public int destinatario { get; set; }

        public void EnviaNotificacion(string mensaje)
        {
            validarDestinatario();

            Console.WriteLine("Enviando SMS...");
            Console.WriteLine($"Número: {destinatario}");
            Console.WriteLine($"Mensaje: {mensaje}");
            Console.WriteLine("SMS enviado correctamente.\n");
        }

        public void validarDestinatario()
        {
            const string patronTelefonoCostaRica = @"^[2-9][0-9]{7}$";

            if (!Regex.IsMatch(destinatario.ToString(), patronTelefonoCostaRica))
            {
                throw new ArgumentException("El destinatario debe ser un número de teléfono válido de Costa Rica.", nameof(destinatario));
            }
        }
    }
}
