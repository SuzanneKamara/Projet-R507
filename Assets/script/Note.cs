using UnityEngine;

public class Note : MonoBehaviour
{
    public bool obstacle;
    public float vitesse = 10f;

    void Update()
    {
        if (GameManager.Instance.etat != GameManager.Etat.EnCours)
        {
            Destroy(gameObject);
            return;
        }

        transform.Translate(0, 0, -vitesse * Time.deltaTime, Space.World);

        if (transform.position.z < -4f)
        {
            if (!obstacle) GameManager.Instance.Rate(); // note verte manquée
            Destroy(gameObject);                         // barre évitée : rien
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<DancerController>() == null) return;

        if (obstacle) GameManager.Instance.Faux();
        else GameManager.Instance.Parfait();

        Destroy(gameObject);
    }
}