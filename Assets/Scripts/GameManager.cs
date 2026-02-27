using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    #region Variables
    private int score = 0;
    private int record = 0;

    [SerializeField]
    private TextMeshProUGUI textScore;
    [SerializeField]
    private TextMeshProUGUI textRecord;
    [SerializeField]
    private TextMeshProUGUI textResult;

    [SerializeField]
    private GameObject panelGameOver;

    private AudioSource audioBox;
    [SerializeField]
    private AudioClip scoreSound;
    #endregion

    private void Start()
    {
        audioBox = GetComponent<AudioSource>();

        record = PlayerPrefs.GetInt("RecordSave", 0);
        textRecord.text = "Best: " + record.ToString();
    }

    #region LayoutFunctions
    public void AddScore()
    {
        score++;
        textScore.text = score.ToString();
        textResult.text = "Score: " + score.ToString();

        if(scoreSound != null)
            audioBox.PlayOneShot(scoreSound);

        if (score > record)
        {
            record = score;
            textRecord.text = "Best: " + record.ToString();

            PlayerPrefs.SetInt("RecordSave", record);
            PlayerPrefs.Save();
        }
    }
        
    public void ShowGameOver()
    {
        panelGameOver.SetActive(true);
        Time.timeScale = 0;
    }
    #endregion

    #region ButtonsFunction

    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void InitialScreen()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Menu");
    }
    #endregion
}
