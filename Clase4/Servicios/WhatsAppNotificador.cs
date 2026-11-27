using Clase4.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Clase4.Servicios
{
    public class WhatsAppNotificador : INotificaciones<string>
    {
        public required string destinatario { get; set; }

        public void EnviaNotificacion(string mensaje)
        {
            validarDestinatario();

            Console.WriteLine("Enviando mensaje por WhatsApp...");
            Console.WriteLine($"Contacto: {destinatario}");
            Console.WriteLine($"Mensaje: {mensaje}");
            Console.WriteLine("Mensaje enviado correctamente.\n");
        }

        public void validarDestinatario()
        {
           const string patronTelefonoCostaRica = @"^\+506[2-9][0-9]{7}$";

            if (string.IsNullOrWhiteSpace(destinatario) || !Regex.IsMatch(destinatario, patronTelefonoCostaRica))
            {
                throw new ArgumentException("El destinatario debe ser un número de teléfono válido de Costa Rica con el código +506.", nameof(destinatario));
            }
        }
    }
}
