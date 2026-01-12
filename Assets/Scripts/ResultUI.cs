using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ResultUI : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI bestScoreText;
    public TextMeshProUGUI bestNameText;

    public Button Restart;
    public Button Menu;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreText.text = "Score: " + SaveData.instance.savedScore.ToString();
        nameText.text = "Nama: " + SaveData.instance.nama;
        bestScoreText.text = "Score: "+ SaveData.instance.savedBestScore.ToString();
        bestNameText.text = "Nama: " + SaveData.instance.namaHigh;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("Result Aktif");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void BackToMainMenu()
    {
        SceneManager.LoadScene(0);
    }

    public void PlayAgain()
    {
        SceneManager.LoadScene(2);
        Debug.Log("Play Again");
    }
}
