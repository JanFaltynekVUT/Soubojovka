class Bytost
{
    private static readonly Random rand = new Random();

    public string Jmeno { get; }
    public int Zivoty { get; set; }
    public int MaxZivoty { get; }

    public int ToHit { get; }      // šance na zásah 1-100
    public int UtokMin { get; }
    public int UtokMax { get; }

    public int Obrana { get; }     // šance blokovat 1-100
    public double Brneni { get; }  


    public Bytost(string jmeno, int toHit, int utokMin, int utokMax, int obrana, double brneni, int maxZivoty)
    {
        Jmeno = jmeno;
        ToHit = toHit;
        UtokMin = utokMin;
        UtokMax = utokMax;
        Obrana = obrana;
        Brneni = brneni;
        MaxZivoty = maxZivoty;
        Zivoty = maxZivoty;
    }

    public bool Nazivu => Zivoty > 0;

    public void Kaput()
    {
        Console.WriteLine($"{Jmeno} je KAPUT! (HP={Zivoty})");
    }

    //provede hody, spočte damage a sníží životy
    public void Utok(Bytost obrance)
    {
        int hitRoll = rand.Next(1, 101);      // 1-100
        int blockRoll = rand.Next(1, 101);    // 1-100

        //Console.WriteLine($"{utocnik.Jmeno} hodil TO HIT {hitRoll} (potřebuje ≤ {utocnik.ToHit})");
        //Console.WriteLine($"{obrance.Jmeno} hodil BLOCK {blockRoll} (blok pokud ≤ {obrance.Obrana})");

        bool trefa = hitRoll <= ToHit && blockRoll > obrance.Obrana;

        if (!trefa)
        {
            Console.WriteLine($"{Jmeno} minul nebo {obrance.Jmeno} zablokoval útok.");
            return;
        }

        // útokní hod mezi utokMin a utokMax
        int utok = rand.Next(UtokMin, UtokMax + 1);
        // Počítáme redukci podle brnění: multiplier = exp(-brneni / rawAttack)
        // výsledné poškození = rawAttack * multiplier, zaokrouhleno => alespoň 1 pokud rawAttack>0
        double multiplier = Math.Exp(-obrance.Brneni / (double)utok);
        double dmgDouble = utok * multiplier;
        int damage = Math.Max(1, (int)Math.Round(dmgDouble, MidpointRounding.AwayFromZero));

        // Aplikuj damage
        obrance.Zivoty -= damage;
        if (obrance.Zivoty < 0) obrance.Zivoty = 0;

        Console.WriteLine($"{Jmeno} zasáhl {obrance.Jmeno}: rawAttack={utok}, brneni={obrance.Brneni:F2}, multiplier={multiplier:F3} => damage={damage}. {obrance.Jmeno} HP: {obrance.Zivoty}/{obrance.MaxZivoty}");

        if (!obrance.Nazivu)
        {
            obrance.Kaput();
        }
    }
}