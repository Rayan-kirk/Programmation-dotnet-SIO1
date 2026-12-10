static int PvApresSoin(int pv, int soin, int pvMax)
{
    return Math.Min(pv + soin, pvMax);
}

Console.Write("Combien avez-vous de PV ? ");
int pv = int.Parse(Console.ReadLine()!);

const int soin = 30;
const int pvMax = 100;

pv = PvApresSoin(pv, soin, pvMax);
Console.WriteLine($"Après la première potion : {pv} PV");

pv = PvApresSoin(pv, soin, pvMax);
Console.WriteLine($"Après la deuxième potion : {pv} PV");

pv = PvApresSoin(pv, soin, pvMax);
Console.WriteLine($"Après la troisième potion : {pv} PV");