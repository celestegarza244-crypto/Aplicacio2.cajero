using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacio2.cajero
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CuentaBancaria cuenta = new CuentaBancaria("127890675", "Celeste Garza", 10000, "5675");
            bool continuar = true;

            Console.WriteLine("Bienvenido al sistema de gestión de cuentas bancarias.");
            Console.WriteLine($"Saldo disponible: {cuenta.ObtenerSaldo():C} ");
            Console.WriteLine("1. Depositar");
            Console.WriteLine("2. Retirar");
            Console.WriteLine("3. Consultar saldo");
            Console.WriteLine("4. Tarjeta de Titular");
            Console.WriteLine("5. Salir");
            Console.Write("Seleccione una opción: ");
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    Console.WriteLine("Saldo actual : 10000");
                    Console.Write("Ingrese el monto a depositar: ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal dep))
                    {
                        cuenta.Depositar(cuenta.Depositar);
                        Console.WriteLine("Depósito realizado. " +
                            "Saldo actual: " + cuenta.ObtenerSaldo());
                    }
                    break;
                case "2":
                    Console.WriteLine("Saldo actual : 10000");
                    Console.Write("Ingrese el monto a retirar: ");
                    decimal montoRetiro = Convert.ToDecimal(Console.ReadLine());
                    try
                    {
                        cuenta.Retirar(montoRetiro);
                        Console.WriteLine("Retiro realizado. " +
                            "Saldo actual: " + cuenta.ObtenerSaldo());
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;
                case "3":
                    Console.WriteLine("Saldo actual: " + cuenta.ObtenerSaldo());
                    break;
                case "4":
                    Console.WriteLine("Titular de la cuenta: " + cuenta.Titular);
                    Console.WriteLine("Número de cuenta: 123456789");
                    Console.WriteLine("Clave interbancaria: 5675");
                    break;
                case "5":
                    continuar = false;
                    break;
                default:
                    Console.WriteLine("Opción inválida. Por favor, intente de nuevo.");
                    break;


            }
            Console.WriteLine("Gracias por usar el sistema de gestión de cuentas bancarias.");
            Console.WriteLine("Presione cualquier tecla para salir.");
        }
    }
}

