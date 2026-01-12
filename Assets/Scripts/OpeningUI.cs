using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class OpeningUI : MonoBehaviour
{

    //peng membuat public dan men Asign btn
    public Button playButton;
    public Button loadButton;
    public Button saveButton;

    public string Nama;

    public TMP_InputField namaInput;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SaveData.instance.loadJsonData();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void IsiData()
    {
        SaveData.instance.nama = namaInput.text;
    }


    //tombol Save bekerja
    public void SaveGame()
    {
        IsiData();
        SaveData.instance.saveJsonData();
        Debug.Log("Saved");
    }


    //tombol load bekerja
    public void LoadGame() 
    {
        SaveData.instance.loadJsonData();
        namaInput.text = SaveData.instance.nama;
        Debug.Log(SaveData.instance.nama);
    }

    //peng tambahkan isinya
    public void PlayGame()
    {
        playButton.gameObject.SetActive(false);
        SceneManager.LoadScene(1);
    }
}
