using System;
using System.Collections.Generic;
using System.Text;

namespace Clase4.Interfaces
{
    public interface INotificaciones<T>
    {
        T destinatario { get; set; }
        void EnviaNotificacion(string mensaje);

        void validarDestinatario();
    }
}
