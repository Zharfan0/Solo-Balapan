using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyController : MonoBehaviour
{
    private GameObject target;
    public float HP;
    public int enemyScore;
    public float speed;

    private GameMaster gameMasterScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player");
        gameMasterScript = GameObject.Find("Game Master").GetComponent<GameMaster>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, target.transform.position, speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Peluru Merah"))
        {
            HP -= 1.0f;
            Destroy(other.gameObject);
            if (HP <= 0)
            {
                Destroy(gameObject);
                gameMasterScript.AddScore(enemyScore);
            }
        }

        if (other.gameObject.CompareTag("Bola Merah"))
        {
            HP -= 0.05f;
            Destroy(other.gameObject);
            if (HP <= 0)
            {
                Destroy(gameObject);
                gameMasterScript.AddScore(enemyScore);
            }
        }

        if (other.gameObject.CompareTag("Bola Orange"))
        {
            Destroy(gameObject);
            gameMasterScript.AddScore(enemyScore);
        }
    }
}
