using UnityEngine;
using TMPro;
using System.IO;
using UnityEngine.SceneManagement;

public class ManagerJoc : MonoBehaviour
{
    public int scor = 0;
    private int highScore = 0;

    public TextMeshProUGUI textScor;
    public GameObject textGameOver;
    private string caleFisier;
    private bool joculSAterminat = false;

  
    public float vitezaInitiala = 5f;
    public float crestereViteza = 0.2f;

    
    public AudioSource casetofonMuzica; 
    public AudioSource casetofonEfecte; 

    public AudioClip sunetColectare;    
    public AudioClip sunetExplozie;     

    void Start()
    {
        caleFisier = Path.Combine(Application.persistentDataPath, "istoric_scoruri.txt");
        ActualizeazaTextScor();
        highScore = PlayerPrefs.GetInt("HighScore", 0);

        if (textGameOver != null) textGameOver.SetActive(false);

        
        if (casetofonMuzica != null && casetofonMuzica.clip != null)
        {
            casetofonMuzica.loop = true; 
            casetofonMuzica.Play();
        }
    }

    public void AdaugaPuncte(int cantitate)
    {
        if (joculSAterminat) return;
        scor += cantitate;
        if (scor < 0) scor = 0;
        ActualizeazaTextScor();

       
        if (cantitate > 0 && casetofonEfecte != null && sunetColectare != null)
        {
            casetofonEfecte.PlayOneShot(sunetColectare); 
        }
    }

    public float ObtineVitezaCurenta()
    {
        return vitezaInitiala + (scor * crestereViteza);
    }

    public void TerminaJocul()
    {
        if (joculSAterminat) return;
        joculSAterminat = true;

        
        if (casetofonMuzica != null) casetofonMuzica.Stop();

        
        if (casetofonEfecte != null && sunetExplozie != null)
        {
            casetofonEfecte.PlayOneShot(sunetExplozie);
        }

        if (scor > highScore)
        {
            highScore = scor;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }

        SalveazaScorInIstoric();

        GeneratorObiecte generator = FindAnyObjectByType<GeneratorObiecte>();
        if (generator != null) generator.CancelInvoke();

        MiscareCos cos = FindAnyObjectByType<MiscareCos>();
        if (cos != null) cos.enabled = false;

       
    }

    void ActualizeazaTextScor()
    {
        if (textScor != null) textScor.text = "Scor: " + scor;
    }

    void SalveazaScorInIstoric()
    {
        string linieNoua = System.DateTime.Now.ToString("dd/MM/yyyy HH:mm") + " - Scor: " + scor + "\n";
        File.AppendAllText(caleFisier, linieNoua);
    }

    void OnGUI()
    {
        if (joculSAterminat)
        {
            GUIStyle stilGameOver = new GUIStyle();
            stilGameOver.fontSize = 70;
            stilGameOver.fontStyle = FontStyle.Bold;
            stilGameOver.normal.textColor = Color.red;
            stilGameOver.alignment = TextAnchor.MiddleCenter;

            GUIStyle stilScoruri = new GUIStyle();
            stilScoruri.fontSize = 35;
            stilScoruri.fontStyle = FontStyle.Bold;
            stilScoruri.normal.textColor = Color.black;
            stilScoruri.alignment = TextAnchor.MiddleCenter;

            GUIStyle stilButon = new GUIStyle(GUI.skin.button);
            stilButon.fontSize = 25;
            stilButon.fontStyle = FontStyle.Bold;
            stilButon.normal.textColor = Color.white;

            GUI.Label(new Rect(0, -100, Screen.width, Screen.height), "GAME OVER", stilGameOver);
            string textAfisat = "YOUR SCORE: " + scor + "   |   HIGHSCORE: " + highScore;
            GUI.Label(new Rect(0, 0, Screen.width, Screen.height), textAfisat, stilScoruri);

            GUI.backgroundColor = Color.green;
            if (GUI.Button(new Rect(Screen.width / 2 - 125, Screen.height / 2 + 100, 250, 60), "PLAY AGAIN", stilButon))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
            GUI.backgroundColor = Color.white;
        }
    }
}