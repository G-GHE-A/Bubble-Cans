using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LogicaNivelDinamic : MonoBehaviour
{
    [Header("Configurare Nivel (Test)")]
    [SerializeField] private int[] idDozeNivel = { 1, 1, 2, 2 }; // Poți pune orice combinație aici
    [SerializeField] private float distantaIntreDoze = 180f;
    [SerializeField] private float pozitieY = -150f;

    [Header("Referințe UI")]
    [SerializeField] private GameObject dozaPrefab;
    [SerializeField] private Transform containerDoze;
    public TextMeshProUGUI textIndiciu;
    public TextMeshProUGUI textCastig;
    public TextMeshProUGUI textUrmatorulNivel;
    public GameObject panouVictorie;

    private int[] solutieCorecta;
    private int[] stareCurenta;
    private Button[] butoanePeSlot;
    private int indexSlotSelectat = -1;

    void Start()
    {
        Nivel nivelCurent = new Nivel("fundal", idDozeNivel);
        Debug.Log($"Nivel pornit | Doze: {idDozeNivel.Length} | Dificultate (combinații posibile): {nivelCurent.CalculeazaDificultate()}");

        GenereazaSolutieSiStare(nivelCurent.idDoze);
        GenereazaDozeUI();

        panouVictorie.SetActive(false);
        ActualizeazaIndiciu();
    }

    void GenereazaSolutieSiStare(int[] doze)
    {
        int n = doze.Length;
        stareCurenta = (int[])doze.Clone();
        solutieCorecta = (int[])doze.Clone();

        // Amestecăm soluția (Fisher-Yates) până când diferă de starea inițială
        int incercari = 0;
        do
        {
            for (int i = n - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (solutieCorecta[i], solutieCorecta[j]) = (solutieCorecta[j], solutieCorecta[i]);
            }
            incercari++;
        }
        while (EsteIdentic(stareCurenta, solutieCorecta) && incercari < 50);
    }

    bool EsteIdentic(int[] a, int[] b)
    {
        for (int i = 0; i < a.Length; i++)
            if (a[i] != b[i]) return false;
        return true;
    }

    void GenereazaDozeUI()
    {
        int n = stareCurenta.Length;
        butoanePeSlot = new Button[n];

        // Centrăm automat dozele pe axa X indiferent că sunt 3, 4 sau 10
        float latimeTotala = (n - 1) * distantaIntreDoze;
        float startX = -latimeTotala / 2f;

        for (int i = 0; i < n; i++)
        {
            GameObject dozaNoua = Instantiate(dozaPrefab, containerDoze);
            dozaNoua.transform.localScale = Vector3.one;

            string caleDoza = Optiuni.gameFolder + "/doza" + stareCurenta[i];
            Sprite spriteDoza = Resources.Load<Sprite>(caleDoza);
            if (spriteDoza != null)
                dozaNoua.GetComponent<Image>().sprite = spriteDoza;
            else
                Debug.LogError("Nu am găsit doza la: Resources/" + caleDoza);

            RectTransform rt = dozaNoua.GetComponent<RectTransform>();
            rt.anchoredPosition = new Vector2(startX + i * distantaIntreDoze, pozitieY);

            Button buton = dozaNoua.GetComponent<Button>();
            butoanePeSlot[i] = buton;

            // Căutăm dinamic pe ce slot se află butonul la momentul click-ului
            buton.onClick.AddListener(() => DozaClick(buton));
        }
    }

    void DozaClick(Button dozaApasata)
    {
        int slotApasat = System.Array.IndexOf(butoanePeSlot, dozaApasata);
        RectTransform rtApasat = dozaApasata.GetComponent<RectTransform>();

        if (indexSlotSelectat == -1)
        {
            indexSlotSelectat = slotApasat;
            rtApasat.anchoredPosition += new Vector2(0, 30);
        }
        else if (indexSlotSelectat == slotApasat)
        {
            rtApasat.anchoredPosition -= new Vector2(0, 30);
            indexSlotSelectat = -1;
        }
        else
        {
            Button primaDoza = butoanePeSlot[indexSlotSelectat];
            RectTransform rtPrima = primaDoza.GetComponent<RectTransform>();
            rtPrima.anchoredPosition -= new Vector2(0, 30);

            // 1. Swap vizual pe ecran
            Vector2 tempPos = rtPrima.anchoredPosition;
            rtPrima.anchoredPosition = rtApasat.anchoredPosition;
            rtApasat.anchoredPosition = tempPos;

            // 2. Swap logic în vectori (pentru dubluri și validare)
            (butoanePeSlot[indexSlotSelectat], butoanePeSlot[slotApasat]) = (butoanePeSlot[slotApasat], butoanePeSlot[indexSlotSelectat]);
            (stareCurenta[indexSlotSelectat], stareCurenta[slotApasat]) = (stareCurenta[slotApasat], stareCurenta[indexSlotSelectat]);

            indexSlotSelectat = -1;
            ActualizeazaIndiciu();

            if (VerificaVictorie())
            {
                panouVictorie.SetActive(true);
                textCastig.text = ManagerLocalizare.instanta.ObtineTextVictorie();
                if (textUrmatorulNivel != null)
                    textUrmatorulNivel.text = ManagerLocalizare.instanta.ObtineTextUrmatorulNivel();

                foreach (Button b in butoanePeSlot)
                    b.gameObject.SetActive(false);
            }
        }
    }

    void ActualizeazaIndiciu()
    {
        int corecte = 0;
        for (int i = 0; i < stareCurenta.Length; i++)
            if (stareCurenta[i] == solutieCorecta[i]) corecte++;

        textIndiciu.text = ManagerLocalizare.instanta.ObtineTextIndiciuTradus(corecte, stareCurenta.Length);
    }

    bool VerificaVictorie()
    {
        return EsteIdentic(stareCurenta, solutieCorecta);
    }
}