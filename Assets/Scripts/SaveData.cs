using System;
using UnityEngine;
using System.IO;
using static CannonType;

public class SaveData : MonoBehaviour
{
    //fungsi save save an (nama, skor)

    public int hitungSkor;
    
    public string nama;
    public string namaHigh;
    public int savedScore;
    public int savedBestScore;
    public static SaveData instance;

    public CannonType selectedCannon;


    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    [Serializable] //decoding encoding menjadi byte
    class jsonData
    {
        public string jsonNama;
        public string jsonNamaHigh;
        public int jsonSkor;
        public int jsonBestSkor;
        public string jsonCannon;

        public int hitungSkor;
    }

    public void saveJsonData()
    {
        if (savedScore > savedBestScore)
        {
            savedBestScore = savedScore;
            namaHigh = nama; // update nama pencetak highscore
        }

        jsonData data = new jsonData();

        data.jsonNama = nama;
        data.jsonNamaHigh = namaHigh;
        data.jsonSkor = savedScore;
        data.jsonBestSkor = savedBestScore;
        data.jsonCannon = selectedCannon.ToString();

        string json = JsonUtility.ToJson(data);
        File.WriteAllText(Application.dataPath + "/savefile.json", json);
    }



    ////untuk hitung best Score
    //public void perhitunganSkor()
    //{
    //    jsonData data = new jsonData(); //membuat object

    //    data.hitungSkor = hitungSkor;

    //    int json = JsonUtility.ToJson(data);
    //}

    public void loadJsonData()
    {
        string path = Application.dataPath + "/savefile.json";
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            jsonData data = JsonUtility.FromJson<jsonData>(json);

            nama = data.jsonNama;
            savedScore = data.jsonSkor;
            namaHigh = data.jsonNamaHigh;
            savedBestScore = data.jsonBestSkor;

            selectedCannon = (CannonType)Enum.Parse(typeof(CannonType), data.jsonCannon);
        }
    }

}
