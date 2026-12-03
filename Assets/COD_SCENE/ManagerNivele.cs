using UnityEngine;
using UnityEngine.SceneManagement;

public class ManagerNivele : MonoBehaviour
{
    public void IncarcaNivel(int numarNivel)
    {
        // Butoanele trimit 1..8, iar lista din Optiuni are indecși 0..7
        Optiuni.indexNivelCurent = numarNivel - 1;

        // Încărcăm mereu aceeași scenă dinamică
        SceneManager.LoadScene("Nivelul_1");
    }
}