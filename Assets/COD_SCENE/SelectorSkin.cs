using UnityEngine;
using TMPro;

public class SelectorSkin : MonoBehaviour
{
    private TMP_Dropdown dropdown;

    void Start()
    {
        dropdown = GetComponent<TMP_Dropdown>();

        // Selectează în dropdown skin-ul care e activ acum
        int indexCurent = dropdown.options.FindIndex(opt => opt.text == Optiuni.gameFolder);
        if (indexCurent >= 0)
        {
            dropdown.value = indexCurent;
        }

        // Ascultă când jucătorul schimbă opțiunea
        dropdown.onValueChanged.AddListener(SchimbaSkin);
    }

    void SchimbaSkin(int index)
    {
        Optiuni.gameFolder = dropdown.options[index].text;
        Debug.Log("Skin schimbat în: " + Optiuni.gameFolder);
    }
}