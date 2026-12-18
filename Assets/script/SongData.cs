using UnityEngine;

[CreateAssetMenu(menuName = "Danse/Chanson")]
public class SongData : ScriptableObject
{
    public string titre;
    public AudioClip clip;
    public float bpm = 120f;
    [Range(0f, 1f)] public float probaBarre = 0.3f;
}