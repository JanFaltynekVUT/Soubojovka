class Program
{
    static void Main()
    {
        // Vytvoříme 1 hráče a 2 příšery
        var hrac = new Bytost("Hráč", toHit: 70, utokMin: 8, utokMax: 15, obrana: 20, brneni: 3.5, maxZivoty: 60);
        var prisera1 = new Bytost("Příšera A", toHit: 55, utokMin: 5, utokMax: 12, obrana: 10, brneni: 1.2, maxZivoty: 30);
        var prisera2 = new Bytost("Příšera B", toHit: 45, utokMin: 6, utokMax: 10, obrana: 15, brneni: 2.0, maxZivoty: 35);

        // Demo: krátká výměna útoků
        ChciZautocit(hrac, prisera1);
        ChciZautocit(prisera1, hrac);
        ChciZautocit(prisera2, hrac);
        ChciZautocit(hrac, prisera2);

        Console.WriteLine("\n--- Post-run stav ---");
        Console.WriteLine($"HP {hrac.Jmeno}: {(hrac.Nazivu ? hrac.Zivoty.ToString() : "mrtvý")}");
        Console.WriteLine($"HP {prisera1.Jmeno}: {(prisera1.Nazivu ? prisera1.Zivoty.ToString() : "mrtvý")}");
        Console.WriteLine($"HP {prisera2.Jmeno}: {(prisera2.Nazivu ? prisera2.Zivoty.ToString() : "mrtvý")}");

        Console.WriteLine("\nStiskni Enter pro ukončení...");
        Console.ReadLine();
    }
    
    public static void ChciZautocit(Bytost utocnik, Bytost obrance)
    {
        if (!utocnik.Nazivu) { Console.WriteLine($"{utocnik.Jmeno} už není naživu a nemůže útočit."); return; }
        if (!obrance.Nazivu) { Console.WriteLine($"{obrance.Jmeno} už je mrtvý."); return; }

        Console.WriteLine($"\n{utocnik.Jmeno} se chystá útočit na {obrance.Jmeno}...");
        utocnik.Utok(obrance);
    }
}