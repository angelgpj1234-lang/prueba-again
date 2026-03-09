int opcion;
do
{
    Console.Clear();
    Console.WriteLine("1. Validar si es mayor de edad");
    Console.WriteLine("2. Bienvenido");
    Console.WriteLine("0. salir");
    opcion = int.Parse(Console.ReadLine());

    switch (opcion)
    {
        case 1:
            Console.Clear();
            Console.WriteLine("Ingrese su edad");
            int edad = int.Parse(Console.ReadLine());

            while (edad < 18)
            {
                Console.WriteLine("Menor de edad");
                Console.WriteLine("Vuelva a intentar");
                edad = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("Edad valida: " + edad);
            Console.WriteLine("presione enter para regresar al menu");
            Console.ReadLine();
            break;
        case 2:
            Console.Clear();
            Console.WriteLine("Hola como estas?");
            Console.WriteLine("presione enter para regresar al menu");
            Console.ReadLine();
            break;
        case 0:
            {
                Console.WriteLine("saliendo....");
                Console.WriteLine("presione enter para cerrar el menu");
                Console.ReadLine();
            }
            break;
        default:
            {
                Console.WriteLine("opcion no valida");
            }
        break;
            
    }
} while (opcion != 0);
