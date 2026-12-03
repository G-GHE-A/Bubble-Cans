using UnityEngine;

public class Nivel
{
    public string numeFundal;
    public int[] idDoze; // Îl pregătim de pe acum pentru etapa următoare (inclusiv dubluri)

    public Nivel(string numeFundal, int[] idDoze)
    {
        this.numeFundal = numeFundal;
        this.idDoze = idDoze;
    }
}
