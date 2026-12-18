using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class DancerController : MonoBehaviour
{
    public float vitesseLaterale = 20f;
    public float forceSaut = 6f;
    int voie;
    float[] voies;
    Rigidbody rb;

    void Awake() => rb = GetComponent<Rigidbody>();

    void Start()
    {
        voies = GameSettings.PositionsVoies();
        voie = voies.Length / 2;                       // voie centrale (ou 2e sur 4)
        transform.position = new Vector3(voies[voie], 1f, 0f);
    }

    void Update()
    {
        if (GameManager.Instance.etat != GameManager.Etat.EnCours) return;

        if ((Input.GetKeyDown(KeyCode.Q) || Input.GetKeyDown(KeyCode.LeftArrow)) && voie > 0) voie--;
        if ((Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) && voie < voies.Length - 1) voie++;

        float x = Mathf.MoveTowards(transform.position.x, voies[voie], vitesseLaterale * Time.deltaTime);
        transform.position = new Vector3(x, transform.position.y, 0f);

        if (Input.GetKeyDown(KeyCode.Space) && Physics.Raycast(transform.position, Vector3.down, 1.1f))
            rb.linearVelocity = new Vector3(0, forceSaut, 0);
    }
}