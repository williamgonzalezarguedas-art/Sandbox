using Clase4.Interfaces;
using Clase4.Servicios;

var emailNotificador = new EmailNotificador("Correo@correo.com");
emailNotificador.EnviaNotificacion("Bienvenido al sistema");

INotificaciones<int> SMSNotificador = new SMSNotificador();
SMSNotificador.destinatario = 88888888; 
SMSNotificador.EnviaNotificacion("Bienvenido al sistema");

WhatsAppNotificador whatsAppNotificador = new WhatsAppNotificador 
{
    destinatario = "+50688888888" 
};
whatsAppNotificador.EnviaNotificacion("Bienvenido al sistema");


Console.WriteLine(Calculadora.Sumar(7, 8));

string nombre = "Bienvenido al sistema";

Console.WriteLine("numero de palabras en la oracion: " + nombre + " es igual: " + nombre.ContarPalabras().ToString());








