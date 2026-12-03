using UnityEngine;

using System.Collections.Generic;
using System.Linq;

public static class Optiuni
{
    public static string gameFolder = "Skin1";
    public static int indexNivelCurent = 0;

    private static List<Nivel> nivele;

    public static List<Nivel> ObtineNivele()
    {
        if (nivele == null)
        {
            nivele = new List<Nivel>
            {
                new Nivel("fundal", new int[] { 1, 2, 3 }),                // Dificultate: 6
                new Nivel("fundal", new int[] { 1, 1, 2, 2 }),             // Dificultate: 6
                new Nivel("fundal", new int[] { 1, 1, 2, 3 }),             // Dificultate: 12
                new Nivel("fundal", new int[] { 1, 2, 3, 4 }),             // Dificultate: 24
                new Nivel("fundal", new int[] { 1, 1, 2, 2, 3 }),          // Dificultate: 30
                new Nivel("fundal", new int[] { 1, 1, 2, 3, 4 }),          // Dificultate: 60
                new Nivel("fundal", new int[] { 1, 1, 2, 2, 3, 3 }),       // Dificultate: 90
                new Nivel("fundal", new int[] { 1, 2, 3, 4, 5 })           // Dificultate: 120
            };

            // Ordonare automată crescătoare după dificultate
            nivele = nivele.OrderBy(n => n.CalculeazaDificultate()).ToList();
        }

        return nivele;
    }

    public static Nivel ObtineNivelCurent()
    {
        var lista = ObtineNivele();
        if (indexNivelCurent < 0 || indexNivelCurent >= lista.Count)
            indexNivelCurent = 0;

        return lista[indexNivelCurent];
    }
}