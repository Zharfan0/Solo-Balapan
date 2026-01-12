using UnityEngine;

public class PeluruTerbang : MonoBehaviour
{
    public float speedPeluru;
    // Update is called once per frame
    Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        transform.Translate(Vector3.forward * speedPeluru * Time.deltaTime);

        if (Vector3.Distance(startPos, transform.position) > 50f) // maksimal jarak 50
        {
            Destroy(gameObject);
        }
    }

}
