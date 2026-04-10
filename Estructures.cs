int queTriar;
Console.WriteLine("Exercici a provar? ");
queTriar = Convert.ToInt32(Console.ReadLine());
switch (queTriar)
{
    case 1:
        Console.WriteLine("Introdueix un número:");
        int num = Convert.ToInt32(Console.ReadLine());

        int suma = 0;
        for (int i = 13; i <= num; i++)
        {
            suma += i;
        }

        Console.WriteLine("La suma és: " + suma);
        break;
    case 2:
        Console.WriteLine("Introdueix un número:");
        int num2 = Convert.ToInt32(Console.ReadLine());

        int comptadorParells = 0;
        int comptadorImparells = 0;
        int sumaParells = 0;
        int sumaImparells = 0;
        int multipelsDe13 = 0;

        for (int i = 1; i <= num2; i++)
        {
            if (i % 2 == 0)
            {
                comptadorParells++;
                sumaParells += i;
            }
            else
            {
                comptadorImparells++;
                sumaImparells += i;
            }

            if (i % 13 == 0)
            {
                multipelsDe13++;
            }
        }

        Console.WriteLine("Números parells: " + comptadorParells);
        Console.WriteLine("Números imparells: " + comptadorImparells);
        Console.WriteLine("Suma dels parells: " + sumaParells);
        Console.WriteLine("Suma dels imparells: " + sumaImparells);
        Console.WriteLine("Múltiples de 13: " + multipelsDe13);
        break;
    case 3:
        Random rnd = new Random();
        int jugador1 = rnd.Next(0, 3);
        int jugador2 = rnd.Next(0, 3);

        string jugada1 = "";
        string jugada2 = "";

        if (jugador1 == 0) jugada1 = "pedra";
        else if (jugador1 == 1) jugada1 = "paper";
        else jugada1 = "tisora";

        if (jugador2 == 0) jugada2 = "pedra";
        else if (jugador2 == 1) jugada2 = "paper";
        else jugada2 = "tisora";

        Console.WriteLine("Jugador 1: " + jugada1);
        Console.WriteLine("Jugador 2: " + jugada2);

        if (jugador1 == jugador2)
        {
            Console.WriteLine("Empat! No hi ha guanyador.");
        }
        else if (
            (jugador1 == 0 && jugador2 == 2) ||
            (jugador1 == 1 && jugador2 == 0) ||
            (jugador1 == 2 && jugador2 == 1))
        {
            Console.WriteLine("Guanya el jugador 1.");
        }
        else
        {
            Console.WriteLine("Guanya el jugador 2.");
        }
        break;
    case 4:
        double saldo = 1000;
        int opcioCaixer;

        Console.WriteLine("=== Caixer Automàtic ===");
        Console.WriteLine("1. Treure efectiu");
        Console.WriteLine("2. Dipòsit");
        Console.WriteLine("3. Consultar saldo");
        Console.WriteLine("Escull una opció:");
        opcioCaixer = Convert.ToInt32(Console.ReadLine());

        switch (opcioCaixer)
        {
            case 1:
                Console.WriteLine("Quant vols treure?");
                double quantitatTreure = Convert.ToDouble(Console.ReadLine());

                if (quantitatTreure > saldo)
                {
                    Console.WriteLine("No es pot treure més del saldo disponible.");
                }
                else if (quantitatTreure <= 0)
                {
                    Console.WriteLine("La quantitat ha de ser major que 0.");
                }
                else
                {
                    saldo -= quantitatTreure;
                    Console.WriteLine("Operació correcta. Nou saldo: " + saldo + " €");
                }
                break;

            case 2:
                Console.WriteLine("Quant vols dipositar?");
                double quantitatDiposit = Convert.ToDouble(Console.ReadLine());

                if (quantitatDiposit <= 0)
                {
                    Console.WriteLine("La quantitat ha de ser major que 0.");
                }
                else
                {
                    saldo += quantitatDiposit;
                    Console.WriteLine("Operació correcta. Nou saldo: " + saldo + " €");
                }
                break;

            case 3:
                Console.WriteLine("Saldo actual: " + saldo + " €");
                break;

            default:
                Console.WriteLine("Opció no vàlida.");
                break;
        }
        break;
    case 5:
        Console.WriteLine("Introdueix l'edat del client:");
        int edat = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Introdueix els ingressos mensuals del client (euros):");
        double ingressos = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Té referència de lloguer anterior positiva? (Sí o No):");
        string referencia = Console.ReadLine().Trim().ToLower();

        Console.WriteLine("Nombre d'infraccions de trànsit greus en els últims 5 anys:");
        int infraccions = Convert.ToInt32(Console.ReadLine());

        bool compleixEdat = edat > 21 && edat < 65;
        bool compleixIngressos = ingressos >= 2500;
        bool compleixReferencia = referencia == "sí" || referencia == "si";
        bool compleixInfraccions = infraccions <= 1;

        if (compleixEdat && compleixIngressos && compleixReferencia && compleixInfraccions)
        {
            Console.WriteLine("El client POT llogar l'apartament.");
        }
        else
        {
            Console.WriteLine("El client NO pot llogar l'apartament.");
        }
        break;
}