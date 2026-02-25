using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
public class BallGenerator : MonoBehaviour
{
    [Header("Configuration")]
    public GameObject ballPrefab; // Glisse ici ta prefab de petite boule
    public int rows = 5;          // Nombre de boules en largeur
    public int columns = 5;       // Nombre de boules en longueur
    public int height = 5;        // Nombre de boules en hauteur
    public float spacing = 0.25f; // L'espacement demandé
    public float explosionForce = 5f; // Force de l'explosion
    private Rigidbody[] childRbs;
    private bool hasFallen = false;
    public InputActionAsset actions;
    InputAction releaseAction;
    IEnumerator coroutineBall;
    void Start()
    {
        GenerateBalls();
        releaseAction = actions.FindAction("Explode");
    }
    IEnumerator ballDissapear()
        {
        yield return new WaitForSeconds(3f);
        foreach (Rigidbody rb in childRbs)
        {
            Destroy(rb.gameObject);
        }
    }
    void GenerateBalls()
    {
        // On boucle sur les 3 dimensions
        for (int x = 0; x < rows; x++)
        {
            for (int y = 0; y < height; y++)
            {
                for (int z = 0; z < columns; z++)
                {
                    // Calcul de la position locale de chaque boule
                    Vector3 spawnPos = new Vector3(x * spacing, y * spacing, z * spacing);

                    // On instancie la boule en tant qu'enfant de cet objet
                    GameObject newBall = Instantiate(ballPrefab, transform);
                    newBall.transform.localPosition = spawnPos;

                    // On s'assure qu'elle est bien Kinematic au début
                    Rigidbody rb = newBall.GetComponent<Rigidbody>();
                    if (rb != null) rb.isKinematic = true;
                }
            }
        }

        // On récupère la liste des Rigidbodies une fois qu'ils sont tous créés
        childRbs = GetComponentsInChildren<Rigidbody>();
        Debug.Log($"Generated {childRbs.Length} balls in a {rows}x{height}x{columns} grid with {spacing} spacing.");
    }

    public void ReleaseBalls()
    {
        if (hasFallen) return;
        hasFallen = true;
        Physics.IgnoreLayerCollision(3, 6, true);
        foreach (Rigidbody rb in childRbs)
        {
            rb.isKinematic = false;
            // Optionnel : petite explosion
            rb.AddExplosionForce(explosionForce, transform.position, 2f, 0.5f, ForceMode.Impulse);
        }
    }

    // Pour tester rapidement dans l'éditeur (appuie sur E en jouant)
    void Update()
    {
        if (releaseAction.WasPressedThisFrame()) 
        {
            ReleaseBalls();
            StartCoroutine(ballDissapear());
        }
    }
}