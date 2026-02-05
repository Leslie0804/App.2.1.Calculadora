using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App._2._1.Calculadora
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CalculadoraSimple calculadora = new CalculadoraSimple();
            InterfazUsuario interfaz = new InterfazUsuario();

            interfaz.MostrarTitulo();
            
            double num1 = interfaz.PedirNumero("| Ingrese el primer número:  ");
            double num2 = interfaz.PedirNumero("| Ingresa el segundo número: ");
            
            interfaz.MostrarMenu();

            int opción;
            do
            {
                opción = interfaz.LeerOpcion();
                double result = 0;
                string operador = "";

                switch (opción)
                {
                    case 1:
                        result = calculadora.Sumar(num1, num2);
                        operador = "+";
                        interfaz.MostrarResultado(num1, num2, result, operador);
                        interfaz.MostrarPausa();
                        break;
                    case 2:
                        result = calculadora.Restar(num1, num2);
                        operador = "-";
                        interfaz.MostrarResultado(num1, num2, result, operador);
                        interfaz.MostrarPausa();
                        break;
                    case 3:
                        result = calculadora.Multiplicar(num1, num2);
                        operador = "*";
                        interfaz.MostrarResultado(num1, num2, result, operador);
                        interfaz.MostrarPausa();
                        break;
                    case 4:
                        try
                        {
                            result = calculadora.Dividir(num1, num2);
                            operador = "/";
                            interfaz.MostrarResultado(num1, num2, result, operador);
                        }
                        catch (DivideByZeroException ex)
                        {
                            interfaz.MostrarError("División por cero no permitida.");
                        }
                        interfaz.MostrarPausa();
                        break;
                    case 5:
                        interfaz.MostrarDespedida();
                        return;
                    default:
                        interfaz.MostrarOpcionInvalida();
                        interfaz.MostrarPausa();
                        break;
                }
            } while (opción != 5);
        }
    }   
}
