using System;
using System.Collections.Generic;
using System.Threading;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("=== Rellotge de text en català ===");
        Console.Write("Vols iniciar el rellotge? (s/n): ");
        string resposta = (Console.ReadLine() ?? "").Trim().ToLower();

        if (resposta != "s" && resposta != "si" && resposta != "sí")
        {
            Console.WriteLine("Programa finalitzat.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("Rellotge iniciat. Mostrant hora cada 5 minuts.");
        Console.WriteLine("Tanca la consola per aturar-lo.");
        Console.WriteLine();

        while (true)
        {
            DateTime ara = DateTime.Now;
            DateTime horaArrodonida = ArrodoneixACincMesProper(ara);

            string textHora = HoraEnCatala(horaArrodonida);

            Console.Clear();
            Console.WriteLine("=== Rellotge de text en català (Word Clock) ===");
            Console.WriteLine($"Hora del sistema: {ara:HH:mm:ss}");
            Console.WriteLine($"Hora mostrada (múltiple de 5): {horaArrodonida:HH:mm}");
            Console.WriteLine();
            Console.WriteLine(textHora);
            Console.WriteLine();
            Console.WriteLine("Tanca la consola per finalitzar.");

            DateTime seguentActualitzacio = CalculaSeguentActualitzacio(ara);
            int msEspera = (int)Math.Max(0, (seguentActualitzacio - DateTime.Now).TotalMilliseconds);
            Thread.Sleep(msEspera);
        }
    }

    // Arrodoneix al múltiple de 5 més proper (0, 5, 10, ..., 55).
    static DateTime ArrodoneixACincMesProper(DateTime dt)
    {
        int minuts = dt.Minute;
        int residu = minuts % 5;
        int minutsArrodonits = residu < 3 ? minuts - residu : minuts + (5 - residu);

        if (minutsArrodonits == 60)
        {
            return new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, 0, 0).AddHours(1);
        }

        return new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, minutsArrodonits, 0);
    }

    // Calcula quan toca la següent actualització (al següent tall de 5 minuts real).
    static DateTime CalculaSeguentActualitzacio(DateTime ara)
    {
        int minutsASeguent = 5 - (ara.Minute % 5);
        if (minutsASeguent == 5) minutsASeguent = 5;

        DateTime baseTemps = new DateTime(ara.Year, ara.Month, ara.Day, ara.Hour, ara.Minute, 0);
        return baseTemps.AddMinutes(minutsASeguent);
    }

    static string HoraEnCatala(DateTime dt)
    {
        int h = dt.Hour;
        int m = dt.Minute;

        if (m == 0)
        {
            return $"Són {HoraEnPunt(h)} en punt";
        }

        // Sistema de "quarts" en català.
        // Referència sobre hora següent (h + 1).
        int horaRef = (h + 1) % 24;

        string franja = m switch
        {
            5 => "És mig quart de",
            10 => "És un quart menys cinc de",
            15 => "És un quart de",
            20 => "És un quart i cinc de",
            25 => "És un quart i mig de",
            30 => "Són dos quarts de",
            35 => "Són dos quarts i cinc de",
            40 => "Són dos quarts i mig de",
            45 => "Són tres quarts de",
            50 => "Són tres quarts i cinc de",
            55 => "Són tres quarts i mig de",
            _ => "Hora no vàlida"
        };

        return $"{franja} {NomHora(horaRef)}";
    }

    static string HoraEnPunt(int hora24)
    {
        int h = hora24 % 24;

        if (h == 0 || h == 24) return "les dotze";
        if (h == 1 || h == 13) return "la una";
        if (h == 2 || h == 14) return "les dues";
        if (h == 3 || h == 15) return "les tres";
        if (h == 4 || h == 16) return "les quatre";
        if (h == 5 || h == 17) return "les cinc";
        if (h == 6 || h == 18) return "les sis";
        if (h == 7 || h == 19) return "les set";
        if (h == 8 || h == 20) return "les vuit";
        if (h == 9 || h == 21) return "les nou";
        if (h == 10 || h == 22) return "les deu";
        if (h == 11 || h == 23) return "les onze";

        return "hora desconeguda";
    }

    static string NomHora(int hora24)
    {
        int h = hora24 % 24;

        var mapa = new Dictionary<int, string>
        {
            { 0, "les dotze" },
            { 1, "la una" },
            { 2, "les dues" },
            { 3, "les tres" },
            { 4, "les quatre" },
            { 5, "les cinc" },
            { 6, "les sis" },
            { 7, "les set" },
            { 8, "les vuit" },
            { 9, "les nou" },
            { 10, "les deu" },
            { 11, "les onze" },
            { 12, "les dotze" },
            { 13, "la una" },
            { 14, "les dues" },
            { 15, "les tres" },
            { 16, "les quatre" },
            { 17, "les cinc" },
            { 18, "les sis" },
            { 19, "les set" },
            { 20, "les vuit" },
            { 21, "les nou" },
            { 22, "les deu" },
            { 23, "les onze" }
        };

        return mapa[h];
    }
}
