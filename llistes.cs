int queTriar;
Console.WriteLine("Exercici a provar? ");
queTriar = Convert.ToInt32(Console.ReadLine());

switch (queTriar)
{
    case 1:
        // codi exercici 1
        int[] llistaC = new int[55];
        Random rnd = new Random();

        // Generar 55 números aleatoris entre 22 i 1559
        for (int i = 0; i < llistaC.Length; i++)
        {
            llistaC[i] = rnd.Next(22, 1560); // 1560 no s'inclou
        }

        // Cercar el valor més petit i el més gran
        int minim = llistaC[0];
        int maxim = llistaC[0];

        for (int i = 1; i < llistaC.Length; i++)
        {
            if (llistaC[i] < minim)
            {
                minim = llistaC[i];
            }

            if (llistaC[i] > maxim)
            {
                maxim = llistaC[i];
            }
        }

        // Mostrar resultats
        Console.WriteLine("Llista generada:");
        for (int i = 0; i < llistaC.Length; i++)
        {
            Console.Write(llistaC[i] + " ");
        }

        Console.WriteLine();
        Console.WriteLine("Valor més petit: " + minim);
        Console.WriteLine("Valor més gran: " + maxim);
        break;
    case 2:
        // codi exercici 2
        int[] llistaC2 = new int[333];
        Random rnd2 = new Random();

        // Generar 333 números aleatoris (rang senzill)
        for (int i = 0; i < llistaC2.Length; i++)
        {
            llistaC2[i] = rnd2.Next(1, 1001);
        }

        // Mitjana de tots els números
        int suma = 0;
        for (int i = 0; i < llistaC2.Length; i++)
        {
            suma += llistaC2[i];
        }
        double mitjana = (double)suma / llistaC2.Length;

        // Quants són múltiples de 4
        int multiplesDe4 = 0;
        for (int i = 0; i < llistaC2.Length; i++)
        {
            if (llistaC2[i] % 4 == 0)
            {
                multiplesDe4++;
            }
        }

        // Quants són més grans que la mitjana
        int majorsQueMitjana = 0;
        for (int i = 0; i < llistaC2.Length; i++)
        {
            if (llistaC2[i] > mitjana)
            {
                majorsQueMitjana++;
            }
        }

        // Mostrar resultats
        Console.WriteLine("Mitjana de tots els números: " + mitjana);
        Console.WriteLine("Números múltiples de 4: " + multiplesDe4);
        Console.WriteLine("Números més grans que la mitjana: " + majorsQueMitjana);
        break;
    case 3:
        // codi exercici 3
        Console.Write("Introdueix una frase: ");
        string cop = Console.ReadLine();

        int comptaA = 0;
        int comptaE = 0;
        int comptaI = 0;
        int comptaO = 0;
        int comptaU = 0;

        for (int i = 0; i < cop.Length; i++)
        {
            char lletra = cop[i];

            if (lletra == 'a' || lletra == 'A')
            {
                comptaA++;
            }
            else if (lletra == 'e' || lletra == 'E')
            {
                comptaE++;
            }
            else if (lletra == 'i' || lletra == 'I')
            {
                comptaI++;
            }
            else if (lletra == 'o' || lletra == 'O')
            {
                comptaO++;
            }
            else if (lletra == 'u' || lletra == 'U')
            {
                comptaU++;
            }
        }

        Console.WriteLine("Número de 'a': " + comptaA);
        Console.WriteLine("Número de 'e': " + comptaE);
        Console.WriteLine("Número de 'i': " + comptaI);
        Console.WriteLine("Número de 'o': " + comptaO);
        Console.WriteLine("Número de 'u': " + comptaU);
        break;
    case 4:
        // codi exercici 4
        decimal saldo = 1000m; // saldo inicial
        int opcioCaixer = 0;
        while (opcioCaixer != 4)
        {
            Console.WriteLine();
            Console.WriteLine("----- CAIXER AUTOMÀTIC -----");
            Console.WriteLine("1. Treure efectiu");
            Console.WriteLine("2. Dipòsit");
            Console.WriteLine("3. Consultar saldo");
            Console.WriteLine("4. Sortir");
            Console.Write("Tria una opció: ");
            opcioCaixer = Convert.ToInt32(Console.ReadLine());
            switch (opcioCaixer)
            {
                case 1:
                    Console.Write("Introdueix quant vols treure: ");
                    decimal importTreure = Convert.ToDecimal(Console.ReadLine());
                    if (importTreure <= 0)
                    {
                        Console.WriteLine("Import no vàlid.");
                    }
                    else if (importTreure > saldo)
                    {
                        Console.WriteLine("No tens prou saldo per fer aquesta operació.");
                    }
                    else
                    {
                        saldo -= importTreure;
                        Console.WriteLine("Retirada feta correctament.");
                    }
                    break;
                case 2:
                    Console.Write("Introdueix quant vols dipositar: ");
                    decimal importDiposit = Convert.ToDecimal(Console.ReadLine());
                    if (importDiposit > 0)
                    {
                        saldo += importDiposit;
                        Console.WriteLine("Dipòsit fet correctament.");
                    }
                    else
                    {
                        Console.WriteLine("Import no vàlid.");
                    }
                    break;

                case 3:
                    Console.WriteLine("El teu saldo actual és: " + saldo + " €");
                    break;

                case 4:
                    Console.WriteLine("Gràcies per utilitzar el caixer.");
                    break;

                default:
                    Console.WriteLine("Opció no vàlida.");
                    break;
            }
        }
        break;
}