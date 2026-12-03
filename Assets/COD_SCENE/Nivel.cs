using UnityEngine;

using System.Collections.Generic;

public class Nivel
{
    public string numeFundal;
    public int[] idDoze;

    public Nivel(string numeFundal, int[] idDoze)
    {
        this.numeFundal = numeFundal;
        this.idDoze = idDoze;
    }

    public long CalculeazaDificultate()
    {
        int n = idDoze.Length;
        Dictionary<int, int> frecvente = new Dictionary<int, int>();

        foreach (int id in idDoze)
        {
            if (frecvente.ContainsKey(id)) frecvente[id]++;
            else frecvente[id] = 1;
        }

        long rezultat = Factorial(n);
        foreach (int k in frecvente.Values)
        {
            rezultat /= Factorial(k);
        }

        return rezultat;
    }

    private long Factorial(int num)
    {
        long f = 1;
        for (int i = 2; i <= num; i++) f *= i;
        return f;
    }
}