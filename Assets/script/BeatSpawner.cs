using UnityEngine;

public class BeatSpawner : MonoBehaviour
{
    public GameObject prefabNote;
    public GameObject prefabBarre;
    public AudioSource audioSource;
    public SongData chansonParDefaut;      // utilisée si on lance la scène seule
    public float zDepart = 30f;
    public float vitesseNote = 10f;        // doit être égale à la vitesse du script Note

    float bpm = 120f;
    float probaBarre = 0.3f;
    float duree;                           // temps de trajet d'une note
    public double debutDsp { get; private set; }
    int prochainTemps;
    float[] voies;

    void Start()
    {
        voies = GameSettings.PositionsVoies();

        var s = GameSettings.chanson != null ? GameSettings.chanson : chansonParDefaut;
        if (s != null)
        {
            bpm = s.bpm;
            probaBarre = s.probaBarre;
            audioSource.clip = s.clip;
        }

        duree = zDepart / vitesseNote;
        debutDsp = AudioSettings.dspTime + 1.0;
        if (audioSource.clip != null)
            audioSource.PlayScheduled(debutDsp);
    }

    void Update()
    {
        if (GameManager.Instance.etat != GameManager.Etat.EnCours) return;

        double t = AudioSettings.dspTime - debutDsp;
        double intervalle = 60.0 / bpm;

        while (prochainTemps * intervalle - duree <= t)
        {
            Generer();
            GameManager.Instance.Battement();
            prochainTemps++;
        }
    }

    void Generer()
    {
        float x = voies[Random.Range(0, voies.Length)];
        bool barre = Random.value < probaBarre;
        GameObject prefab = barre ? prefabBarre : prefabNote;
        float y = barre ? 0.25f : 1f;
        GameObject go = Instantiate(prefab, new Vector3(x, y, zDepart), Quaternion.identity);
        go.GetComponent<Note>().vitesse = vitesseNote;
    }
}