using System;

class Program
{
    static void Main(string[] args)
    {
        bool ejecutarMenuPrincipal = true;

        while (ejecutarMenuPrincipal)
        {
            Console.Clear();
            Console.WriteLine("=== Menú de Programas Variados ===");
            Console.WriteLine("a. Cálculos de Salario");
            Console.WriteLine("b. Cálculos de Temperatura");
            Console.WriteLine("c. Programas Variados");
            Console.WriteLine("d. Otros programas");
            Console.WriteLine("s. Salir del Sistema");
            Console.Write("\nSeleccione una categoría: ");

            string opcionPrincipal = Console.ReadLine().ToLower();

            switch (opcionPrincipal)
            {
                case "a":
                    MostrarSubmenuSalarios();
                    break;

                case "b":
                    Console.Clear();
                    Console.WriteLine("Menú de Cálculos de Temperatura ");
                    Console.ReadLine();
                    break;

                case "c":
                    Console.Clear();
                    Console.WriteLine("Menú de Programas Variados.");
                    Console.ReadLine();
                    break;

                case "d":
                    Console.Clear();
                    Console.WriteLine("Menú de Otros Programas");
                    Console.ReadLine();
                    break;

                case "s":
                    ejecutarMenuPrincipal = false;
                    Console.WriteLine("Saliendo del programa.");
                    break;

                default:
                    Console.WriteLine("Opción erronea. Presione Enter para intentar de nuevo.");
                    Console.ReadLine();
                    break;
            }
        }
    }

    
    static void MostrarSubmenuSalarios()
    {
        bool ejecutarSubmenu = true;

        while (ejecutarSubmenu)
        {
            Console.Clear();
            Console.WriteLine(" Submenú: Cálculos de Salario ");
            Console.WriteLine("1. Calcula el descuento aplicado a las horas trabajadas");
            Console.WriteLine("2. Cálculo de Salario Neto");
            Console.WriteLine("3. Cálculo de otro programa de salario");
            Console.WriteLine("4. Salir al Menú Principal");
            Console.Write("\nSeleccione un programa: ");

            string opcionSubmenu = Console.ReadLine();

            switch (opcionSubmenu)
            {
                case "1":
                    Console.Clear();
                   
                    Console.WriteLine("\nPresione Enter para volver al menú de salarios.");
                    Console.ReadLine();
                    break;

                case "2":
                    Console.Clear();
                    
                    Console.WriteLine("[Ejecutando] Cálculo de Salario Neto..");
                    Console.WriteLine("\nPresione Enter para volver al menú de salarios.");
                    Console.ReadLine();
                    break;

                case "3":
                    Console.Clear();
                    Console.WriteLine("[Ejecutando] Cálculo de otro programa...");
                    Console.WriteLine("\nPresione Enter para volver al menú de salarios.");
                    Console.ReadLine();
                    break;

                case "4":
                    
                    ejecutarSubmenu = false;
                    break;

                default:
                    Console.WriteLine("Opción no válida. Presione Enter para intentar de nuevo.");
                    Console.ReadLine();
                    break;
            }
        }
    }s
    static void ProgramaDescuentoHoras()
    {
        Console.WriteLine("=== Programa 1: Descuento de Horas Trabajadas ===");

        Console.Write("Ingrese las horas trabajadas: ");
        string entrada = Console.ReadLine();

       
        Console.WriteLine($"Procesando las {entrada} horas... (Simulación del cálculo)");
    }
}