using UnityEngine;
using UnityEngine.UI;

public class IncarcatorFundal : MonoBehaviour
{
    void Start()
    {
        // Creăm un obiect Nivel de test (care cere fișierul "fundal")
        Nivel nivelCurent = new Nivel("fundal", new int[] { 1, 2, 3 });

        // Construim calea dinamică: ex. "Skin1/fundal"
        string caleResursa = Optiuni.gameFolder + "/" + nivelCurent.numeFundal;

        // Încărcăm imaginea din Assets/Resources/Skin1/fundal
        Sprite spriteNou = Resources.Load<Sprite>(caleResursa);

        if (spriteNou != null)
        {
            GetComponent<Image>().sprite = spriteNou;
        }
        else
        {
            Debug.LogError("Nu am găsit imaginea la calea: Resources/" + caleResursa);
        }
    }
}
