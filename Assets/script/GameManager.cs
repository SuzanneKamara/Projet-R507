using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public enum Etat { EnCours, Victoire, Defaite }
    public static GameManager Instance;

    public Etat etat = Etat.EnCours;
    public float duree = 60f;
    public Light lumiere;

    float temps;
    int score;
    public int combo;
    float jauge = 50f;
    float flash;

    void Awake() => Instance = this;

    int Multiplicateur => Mathf.Min(1 + combo / 5, 4);

    void Update()
    {
        if (etat != Etat.EnCours)
        {
            if (Input.GetKeyDown(KeyCode.R))
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        temps += Time.deltaTime;
        if (temps >= duree) etat = Etat.Victoire;

        // la couleur de la lumière suit le combo
        if (lumiere != null)
        {
            flash = Mathf.Lerp(flash, 0f, 6f * Time.deltaTime);
            lumiere.color = Color.HSVToRGB((combo * 0.04f) % 1f, 0.6f, 1f);
            lumiere.intensity = 1f + flash;
        }
    }

    public void Battement() => flash = 1f;

    public void Parfait()
    {
        combo++;
        score += 100 * Multiplicateur;
        ChangerJauge(+5f);
    }

    public void Rate() { combo = 0; ChangerJauge(-8f); }
    public void Faux() { combo = 0; ChangerJauge(-15f); }

    void ChangerJauge(float d)
    {
        jauge = Mathf.Clamp(jauge + d, 0f, 100f);
        if (jauge <= 0f) etat = Etat.Defaite;
    }

    string Rang() => score >= 4000 ? "S" : score >= 2500 ? "A" : "B";

    void OnGUI()
    {
        var s = new GUIStyle(GUI.skin.label) { fontSize = 24 };
        GUI.Label(new Rect(10, 10, 700, 40),
            $"Score : {score}   Combo : {combo} (x{Multiplicateur})   Temps : {Mathf.CeilToInt(duree - temps)}", s);

        GUI.Label(new Rect(10, 50, 200, 30), "Public", s);
        GUI.Box(new Rect(110, 55, 300, 22), "");
        GUI.Box(new Rect(110, 55, 3f * jauge, 22), "");

        if (etat != Etat.EnCours)
        {
            s.alignment = TextAnchor.MiddleCenter;
            s.fontSize = 56;
            string msg = etat == Etat.Victoire
                ? $"SPECTACLE REUSSI ! Rang {Rang()}"
                : "LE PUBLIC S'EN VA...";
            GUI.Label(new Rect(0, 0, Screen.width, Screen.height - 80), msg, s);
            s.fontSize = 24;
            GUI.Label(new Rect(0, Screen.height / 2f + 20, Screen.width, 40), "R pour rejouer", s);
        }
    }
}