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
            double numero;
            bool esValido = false;
            do
            {
                Console.Write(mensaje);
                string entrada = Console.ReadLine();
                if (double.TryParse(entrada, out numero))
                {
                    esValido = true;
                }
                else
                {
                    MostrarError("Entrada no válida. Por favor, ingrese un número.");
                }
            } while (!esValido);
            return numero;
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
            int opcion;
            if (int.TryParse(Console.ReadLine(), out opcion))
            {
                return opcion;
            }
            return -1; // Retorna un valor inválido si no se puede parsear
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

        public void MostrarPausa()
        {
            Console.WriteLine("Presione cualquier tecla para continuar...");
            Console.ReadKey();
            Console.Clear();
        }
    }
}
