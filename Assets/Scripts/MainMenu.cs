using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public TMP_InputField player1NameInput;
    public TMP_InputField player2NameInput;

    public void StartRace()
    {
        string name1 = player1NameInput.text.Trim();
        string name2 = player2NameInput.text.Trim();

        if (name1 == "") name1 = "Player 1";
        if (name2 == "") name2 = "Player 2";

        PlayerPrefs.SetString("Player1Name", name1);
        PlayerPrefs.SetString("Player2Name", name2);
        PlayerPrefs.Save();

        SceneManager.LoadScene("Race");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}