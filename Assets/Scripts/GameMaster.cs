using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using static CannonType;

public class GameMaster : MonoBehaviour
{
    public GameObject cannonBiru;
    public GameObject cannonHijau;
    public GameObject cannonUngu;

    public GameObject normalEnemy;
    public GameObject smallEnemy;
    public GameObject bigEnemy;

    public GameObject SavedData;
    public GameObject gameManager;

    private float spawnNormalEnemyTimer;
    private float spawnSmallEnemyTimer;
    private float spawnBigEnemyTimer;

    public TextMeshProUGUI scoreText;
    private int score;

    

    void Awake()
    {
        SpawnSelectedCannon();

        score = 0;
        scoreText.text = "Score: " + score;

        spawnNormalEnemyTimer = Random.Range(1, 3);
        spawnSmallEnemyTimer = Random.Range(5, 10);
        spawnBigEnemyTimer = Random.Range(4, 7);
    }

    void SpawnSelectedCannon()
    {
        switch (SaveData.instance.selectedCannon)
        {
            case CannonType.Biru:
                SpawnCannonBiru();
                break;

            case CannonType.Hijau:
                SpawnCannonHijau();
                break;

            case CannonType.Ungu:
                SpawnCannonUngu();
                break;
        }
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        //percobaan memilih pemain
        //if (gameManager.GetComponent<PlayerSelectionScript>().cekHijau() == true)
        //{
        //    SpawnCannonHijau();
        //}

        //if (gameManager.GetComponent<PlayerSelectionScript>().cekBiru() == true)
        //{
        //    SpawnCannonBiru();
        //}

        //if (gameManager.GetComponent<PlayerSelectionScript>().cekUngu() == true)
        //{
        //    SpawnCannonUngu();
        //}

        spawnNormalEnemyTimer -= Time.deltaTime;
        spawnSmallEnemyTimer -= Time.deltaTime;
        spawnBigEnemyTimer -= Time.deltaTime;

        if (spawnNormalEnemyTimer < 0)
        {
            spawnNormalEnemyTimer = Random.Range(1, 3);
            Instantiate(normalEnemy, generateRandomPos(), normalEnemy.transform.rotation);
        }

        if (spawnSmallEnemyTimer < 0)
        {
            spawnSmallEnemyTimer = Random.Range(5, 10);
            Instantiate(smallEnemy, generateRandomPos(), smallEnemy.transform.rotation);
        }

        if (spawnBigEnemyTimer < 0)
        {
            spawnBigEnemyTimer = Random.Range(4, 7);
            Instantiate(bigEnemy, generateRandomPos(), bigEnemy.transform.rotation);
        }

        if (spawnNormalEnemyTimer < 0)
        {
            spawnNormalEnemyTimer = Random.Range(1, 3);

            Vector3 pos = generateRandomPos();
            GameObject enemy = Instantiate(normalEnemy, pos, Quaternion.identity);

            enemy.transform.LookAt(Vector3.zero); // menghadap cannon
        }

    }


    Vector3 generateRandomPos()
    {
        int randomSide = Random.Range(1, 5);

        float x = 0f;
        float y = 1f;   // tinggi tetap
        float z = 0f;

        float mapLimit = 50f;

        if (randomSide == 1) // depan
        {
            x = Random.Range(-mapLimit, mapLimit);
            z = mapLimit;
        }
        else if (randomSide == 2) // belakang
        {
            x = Random.Range(-mapLimit, mapLimit);
            z = -mapLimit;
        }
        else if (randomSide == 3) // kiri
        {
            x = -mapLimit;
            z = Random.Range(-mapLimit, mapLimit);
        }
        else if (randomSide == 4) // kanan
        {
            x = mapLimit;
            z = Random.Range(-mapLimit, mapLimit);
        }

        return new Vector3(x, y, z);
    }


    public void AddScore(int scoreToAdd)
    {
        // Tambahkan skor saat ini
        score += scoreToAdd;

        // Update UI
        scoreText.text = "Score: " + score.ToString();

        // Update skor terakhir
        SaveData.instance.savedScore = score;

        // Ambil bestScore dari SaveData
        int bestScore = 0;
        if (!string.IsNullOrEmpty(SaveData.instance.savedBestScore.ToString()))
        {
            int.TryParse(SaveData.instance.savedBestScore.ToString(), out bestScore);
        }

        // Update highscore jika perlu
        if (score > bestScore)
        {
            SaveData.instance.savedBestScore = score;
            SaveData.instance.namaHigh = SaveData.instance.nama; //save namaHigh
        }

        // Simpan semua ke file
        SaveData.instance.saveJsonData();
    }




    void SpawnCannonBiru()
    {
        GameObject cannon = Instantiate(
            cannonBiru,
            new Vector3(0f, 1f, 2f),
            Quaternion.identity
        );
    }

    void SpawnCannonHijau()
    {
        GameObject cannon = Instantiate(
            cannonHijau,
            new Vector3(0f, 1f, 2f),
            Quaternion.identity
        );
    }


    void SpawnCannonUngu()
    {
        GameObject cannon = Instantiate(
            cannonUngu,
            new Vector3(0f, 1f, 2f),
            Quaternion.identity
        );
    }

}
