class Programa_Ejercicios
{
    static void Main(string[] args)
    {
        int opcion;

        do
        {
            Console.WriteLine("Introduce un número del 1 al 3. Otro número para salir:");
            opcion = int.Parse(Console.ReadLine());

            if (opcion == 1) Ejercicio1();
            else if (opcion == 2) Ejercicio2();
            else if (opcion == 3) Ejercicio3();

        } while (opcion >= 1 && opcion <= 3);
    }


    static void Ejercicio1()
    {
        Console.WriteLine("Ejercicio 1 - Datos personales.");
        int edad = LeerEntero("Introduce tu edad: ");
        double altura = LeerDouble("Introduce tu altura en metros (utiliza . = 1.75): ");

        Console.WriteLine("Introduce tu nombre:");
        string nombre = Console.ReadLine() ?? "";

        int edadMasDiez = edad + 10;
        double alturaEnCm = altura * 1.00;

        Console.WriteLine();
        Console.WriteLine($"Hola {nombre}, en 10 años tendrás {edadMasDiez} años y medirás {alturaEnCm} cm.");

        Console.WriteLine("Pulsa cualquier tecla para continuar...");
        Console.ReadKey();
    }

    static void Ejercicio2()
    {
        Console.WriteLine("Ejercicio 2 - Volumen de un cilindro.");

        double radio = LeerDouble("Introduce el radio del cilindro (metro) ");
        double altura = LeerDouble("Introduce la altura del cilindro (metro) ");

        double volumenM3 = Math.PI * Math.Pow(radio,2) * altura;
        double volumenLitros = volumenM3 * 1000;

        Console.WriteLine();
        Console.WriteLine($"El volumen del cilindro es {volumenM3:F2} m³ o {volumenLitros:F2} litros.");

        Console.WriteLine("Pulsa cualquier tecla para continuar...");
        Console.ReadKey();
    }

    static void Ejercicio3()
    {
        Console.WriteLine("Ejercicio 3 Ecuación.");

        double a = LeerDouble("Introduce el valor de a (coeficiente de x^2): ");
        double b = LeerDouble("Introduce el valor de b (coeficiente de x): ");
        double c = LeerDouble("Introduce el valor de c (constante): ");

        if (Math.Abs(a) > 1e-12)
        {
            Console.WriteLine("A es 0: la ecuación no es de segundo grado.");
            if (Math.Abs(b) < 1e-12)
            {
                if (Math.Abs(c) < 1e-12) Console.WriteLine("La ecuación tiene infinitas soluciones.");
                else Console.WriteLine("La ecuación no tiene solución.");
            }

            else
            {
                double x = -c / b;
                C+onsole.WriteLine($"La solcuion es x = {x:F2}");
            }

            Console.WriteLine("Pulsa cualquier tecla para continuar...");
            Console.ReadKey();
            return;
        }

        double D = b * b - 4 * a * c;

        Console.WriteLine($"Discriminante D = {D}");

        if (D > 0)
        {

            double sqrtD = Math.Sqrt(D);
            double x1 = (-b + sqrtD) / (2 * a);
            double x2 = (-b - sqrtD) / (2 * a);
            Console.WriteLine("Tiene dos soluciones reales:");
            Console.WriteLine($"x1 = {x1:F2}");
            Console.WriteLine($"x2 = {x2:F2}");
        }
        else if (Math.Abs(D) < 1e-12)
        {
            double x = -b / (2 * a);
            Console.WriteLine("Tiene una solución real:");
            Console.WriteLine($"x = {x:F2}");
        }
        else
        {
            double sqrtAbsD = Math.Sqrt(-D);
            double realPart = -b / (2 * a);
            double imagPart = sqrtAbsD / (2 * a);
            Console.WriteLine("Tiene dos soluciones complejas:");
            Console.WriteLine($"x1 = {realPart:F2} + {imagPart:F2}i");
            Console.WriteLine($"x2 = {realPart:F2} - {imagPart:F2}i");
        }

        Console.WriteLine("Pulsa cualquier tecla para continuar...");
        Console.ReadKey();
    }

    static int LeerEntero(string mensaje)
    {
        int valor;
        Console.Write(mensaje);
        while (!int.TryParse(Console.ReadLine(), out valor))
        {
            Console.Write("Entrada no válida. " + mensaje);
        }
        return valor;
    }

    static double LeerDouble(string mensaje)
    {
        double valor;
        Console.Write(mensaje);
        while (!double.TryParse(Console.ReadLine(), out valor))
        {
            Console.Write("Entrada no válida. " + mensaje);
        }
        return valor;
    }
}


