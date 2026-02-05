using System;

namespace App._2._1.Calculadora
{
    public class InterfazUsuario
    {
        public void MostrarTitulo()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"===================================");
            Console.WriteLine($"|      Calculadora Simple         |");
            Console.WriteLine($"===================================");
            Console.ResetColor();
        }

        public double PedirNumero(string mensaje)
        {
            Console.Write(mensaje);
            return Convert.ToDouble(Console.ReadLine());
        }

        public void MostrarMenu()
        {
            Console.WriteLine($"===================================");
            Console.WriteLine($"| 1. Suma                         |");
            Console.WriteLine($"| 2. Resta                        |");
            Console.WriteLine($"| 3. Multiplicación               |");
            Console.WriteLine($"| 4. División                     |");
            Console.WriteLine($"===================================");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"| 5. Salir                        |");
            Console.ResetColor();
            Console.WriteLine($"===================================");
            Console.Write("Seleccione una opción: ");
            Console.WriteLine("");
        }

        public int LeerOpcion()
        {
            return int.Parse(Console.ReadLine());
        }

        public void MostrarResultado(double num1, double num2, double resultado, string operador)
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine($"Resultado: {num1} {operador} {num2} = {resultado}");
            Console.ResetColor();
        }

        public void MostrarError(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Error: {mensaje}");
            Console.ResetColor();
        }

        public void MostrarDespedida()
        {
            Console.WriteLine("Saliendo de la calculadora. ¡Hasta luego!");
        }

        public void MostrarOpcionInvalida()
        {
            Console.WriteLine("Opción no válida. Por favor, seleccione una opción del 1 al 5.");
        }
    }
}
