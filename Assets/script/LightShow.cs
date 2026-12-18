using System.Collections.Generic;
using UnityEngine;

public class LightShow : MonoBehaviour
{
    public BeatSpawner spawner;
    public Light[] spots;
    public Material matDalle;
    public float intensiteSpot = 40f;
    public float amplitudeBalayage = 30f;
    public int lignes = 18;
    public float zDebut = -4f;

    float bpm = 120f;
    readonly List<Material> mats = new List<Material>();
    readonly List<int> parites = new List<int>();

    void Start()
    {
        var s = GameSettings.chanson != null ? GameSettings.chanson : spawner.chansonParDefaut;
        if (s != null) bpm = s.bpm;
        CreerDalles();
    }

    void CreerDalles()
    {
        float[] voies = GameSettings.PositionsVoies();
        var parent = new GameObject("Dalles").transform;

        for (int r = 0; r < lignes; r++)
        {
            for (int c = 0; c < voies.Length; c++)
            {
                GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(cube.GetComponent<Collider>());      // le sol reste le vrai support
                cube.transform.SetParent(parent);
                cube.transform.position = new Vector3(voies[c], 0.03f, zDebut + r * 2f);
                cube.transform.localScale = new Vector3(1.8f, 0.05f, 1.8f);

                var m = new Material(matDalle);
                m.EnableKeyword("_EMISSION");
                cube.GetComponent<Renderer>().material = m;
                mats.Add(m);
                parites.Add((r + c) % 2);
            }
        }
    }

    void Update()
    {
        if (GameManager.Instance == null) return;

        // position dans la musique, en temps : 3.25 = un quart après le 4e temps
        double t = AudioSettings.dspTime - spawner.debutDsp;
        float posTemps = (float)(t * bpm / 60.0);
        int temps = Mathf.FloorToInt(posTemps);
        float pulse = Mathf.Pow(1f - (posTemps - temps), 3f);   // 1 sur le temps, puis redescend

        float teinte = GameManager.Instance.combo * 0.04f;

        // spots : couleur selon le combo, flash sur le temps, balayage selon le BPM
        for (int i = 0; i < spots.Length; i++)
        {
            spots[i].color = Color.HSVToRGB((teinte + i * 0.2f) % 1f, 0.8f, 1f);
            spots[i].intensity = intensiteSpot * (0.5f + pulse);

            float lacet = Mathf.Sin(Time.time * bpm / 60f * Mathf.PI * 0.5f + i * 1.3f) * amplitudeBalayage;
            spots[i].transform.rotation = Quaternion.Euler(70f, lacet, 0f);
        }

        // dalles : damier qui s'inverse à chaque temps
        Color couleur = Color.HSVToRGB((teinte + 0.5f) % 1f, 0.9f, 1f);
        for (int i = 0; i < mats.Count; i++)
        {
            bool allumee = ((parites[i] + temps) & 1) == 0;
            float force = allumee ? 0.4f + pulse * 1.6f : 0.08f;
            mats[i].SetColor("_EmissionColor", couleur * force);
        }
    }
}