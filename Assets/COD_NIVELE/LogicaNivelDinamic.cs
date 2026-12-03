using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LogicaNivelDinamic : MonoBehaviour
{
    [Header("Setări Poziționare")]
    [SerializeField] private float distantaIntreDoze = 180f;
    [SerializeField] private float pozitieY = -150f;

    [Header("Referințe UI")]
    [SerializeField] private GameObject dozaPrefab;
    [SerializeField] private Transform containerDoze;
    public TextMeshProUGUI textIndiciu;
    public TextMeshProUGUI textCastig;
    public TextMeshProUGUI textUrmatorulNivel;
    public GameObject butonUrmatorulNivel;
    public GameObject panouVictorie;

    private int[] solutieCorecta;
    private int[] stareCurenta;
    private Button[] butoanePeSlot;
    private int indexSlotSelectat = -1;

    void Start()
    {
        IncarcaNivelCurent();
    }

    public void IncarcaNivelCurent()
    {
        // Curăță dozele din nivelul anterior (dacă există)
        if (butoanePeSlot != null)
        {
            foreach (Button b in butoanePeSlot)
            {
                if (b != null) Destroy(b.gameObject);
            }
        }

        indexSlotSelectat = -1;
        Nivel nivelCurent = Optiuni.ObtineNivelCurent();

        Debug.Log($"Nivel {Optiuni.indexNivelCurent + 1} | Doze: {nivelCurent.idDoze.Length} | Dificultate: {nivelCurent.CalculeazaDificultate()}");

        GenereazaSolutieSiStare(nivelCurent.idDoze);
        GenereazaDozeUI();

        panouVictorie.SetActive(false);
        ActualizeazaIndiciu();
    }

    public void TreciLaUrmatorulNivel()
    {
        if (Optiuni.indexNivelCurent + 1 < Optiuni.ObtineNivele().Count)
        {
            Optiuni.indexNivelCurent++;
            IncarcaNivelCurent();
        }
    }

    void GenereazaSolutieSiStare(int[] doze)
    {
        int n = doze.Length;
        stareCurenta = (int[])doze.Clone();
        solutieCorecta = (int[])doze.Clone();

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

        // Ajustează distanța dacă sunt multe doze ca să nu iasă de pe ecran
        float distantaActiva = n > 7 ? 140f : distantaIntreDoze;
        float latimeTotala = (n - 1) * distantaActiva;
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
            rt.anchoredPosition = new Vector2(startX + i * distantaActiva, pozitieY);

            Button buton = dozaNoua.GetComponent<Button>();
            butoanePeSlot[i] = buton;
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

            Vector2 tempPos = rtPrima.anchoredPosition;
            rtPrima.anchoredPosition = rtApasat.anchoredPosition;
            rtApasat.anchoredPosition = tempPos;

            (butoanePeSlot[indexSlotSelectat], butoanePeSlot[slotApasat]) = (butoanePeSlot[slotApasat], butoanePeSlot[indexSlotSelectat]);
            (stareCurenta[indexSlotSelectat], stareCurenta[slotApasat]) = (stareCurenta[slotApasat], stareCurenta[indexSlotSelectat]);

            indexSlotSelectat = -1;
            ActualizeazaIndiciu();

            if (VerificaVictorie())
            {
                panouVictorie.SetActive(true);
                panouVictorie.transform.SetAsLastSibling(); // Aduce panoul mereu în față

                bool existaNivelUrmator = Optiuni.indexNivelCurent + 1 < Optiuni.ObtineNivele().Count;
                if (butonUrmatorulNivel != null)
                    butonUrmatorulNivel.SetActive(existaNivelUrmator);

                if (ManagerLocalizare.instanta != null)
                {
                    textCastig.text = ManagerLocalizare.instanta.ObtineTextVictorie();
                    if (existaNivelUrmator && textUrmatorulNivel != null)
                        textUrmatorulNivel.text = ManagerLocalizare.instanta.ObtineTextUrmatorulNivel();
                }
                else
                {
                    textCastig.text = "PERFECT!";
                    if (existaNivelUrmator && textUrmatorulNivel != null)
                        textUrmatorulNivel.text = "URMĂTORUL NIVEL";
                }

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

        if (ManagerLocalizare.instanta != null)
            textIndiciu.text = ManagerLocalizare.instanta.ObtineTextIndiciuTradus(corecte, stareCurenta.Length);
        else
            textIndiciu.text = $"Doze corecte: {corecte} / {stareCurenta.Length}";
    }

    bool VerificaVictorie()
    {
        return EsteIdentic(stareCurenta, solutieCorecta);
    }
}