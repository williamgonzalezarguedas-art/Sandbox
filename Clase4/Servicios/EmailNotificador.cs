using Clase4.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Clase4.Servicios
{
    public class EmailNotificador : INotificaciones<string>
    {
        public string destinatario { get; set; }

        public EmailNotificador (string destinatario)
        {
            this.destinatario = destinatario;
        }

        public void EnviaNotificacion(string mensaje)
        {
            validarDestinatario();

            Console.WriteLine("Enviando correo electrónico...");
            Console.WriteLine($"Para: {destinatario}");
            Console.WriteLine($"Mensaje: {mensaje}");
            Console.WriteLine("Correo enviado correctamente.\n");
        }

        public void validarDestinatario()
        {
            const string patronCorreo = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            if (!Regex.IsMatch(destinatario, patronCorreo))
            {
                throw new ArgumentException("El destinatario debe ser un correo electrónico válido.", nameof(destinatario));
            }

        }
    }
}
