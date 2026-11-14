using UnityEngine.Rendering;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(100)]
public class RaceManager : MonoBehaviour
{
    public static RaceManager Instance { get; private set; }
    public Transform player1;
    public Transform player2;
    public Camera mainCamera;
    public Transform finishLine;

    public TMP_Text resultText;
    public TMP_Text timerText;
    public TMP_Text highscoreText;
    public GameObject rematchButton;
    public GameObject pausePanel;
    public Volume pickupVolume;
    private bool isPaused;
    public TMP_Text player1NameTag;
    public TMP_Text player2NameTag;

    private Collider2D collider1;
    private Collider2D collider2;
    private bool raceFinished;
    private float raceTime;
    private float bestTime;

    private string player1Name;
    private string player2Name;
    private string bestTimeName;

    void Awake()
{
    if (Instance != null && Instance != this)
    {
        Destroy(gameObject);
        return;
    }

    Instance = this;
}

void OnDestroy()
{
    if (Instance == this)
    {
        Instance = null;
    }
}

    void Start()
    {
        Time.timeScale = 1f;

        collider1 = player1.GetComponent<Collider2D>();
        collider2 = player2.GetComponent<Collider2D>();

        player1Name = PlayerPrefs.GetString("Player1Name", "Player 1");
        player2Name = PlayerPrefs.GetString("Player2Name", "Player 2");

        if (player1NameTag != null)
        {
            player1NameTag.text = player1Name;
        }

        if (player2NameTag != null)
        {
            player2NameTag.text = player2Name;
        }

        resultText.text = "";
        rematchButton.SetActive(false);

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }

        bestTime = PlayerPrefs.GetFloat("RaceBestTime", 0f);
        bestTimeName = PlayerPrefs.GetString("RaceBestTimeName", "");
        ShowBestTime();
    }

    void LateUpdate()
    {
        if (raceFinished || isPaused) return;

        raceTime += Time.deltaTime;
        timerText.text = $"Time: {raceTime:0.00} s";

        if (pickupVolume != null)
{
    if (raceTime >= 17f)
    {
        if (raceTime >= 34f)
        pickupVolume.weight = 1f;
    }
    else
    {
        pickupVolume.weight = 0f;
    }
}
        if (finishLine != null)
        {
            float finishX = finishLine.position.x;
            float player1X = player1.position.x;
            float player2X = player2.position.x;

            if (player1X >= finishX || player2X >= finishX)
            {
                if (Mathf.Abs(player1X - player2X) < 0.01f)
                {
                    EndRace("It's a tie!", true, player1Name + " & " + player2Name);
                }
                else if (player1X > player2X)
                {
                    EndRace($"{player1Name} won!!", true, player1Name);
                }
                else
                {
                    EndRace($"{player2Name} won!!", true, player2Name);
                }

                return;
            }
        }

        float leftEdge = mainCamera.ViewportToWorldPoint(
            new Vector3(0f, 0.5f, 0f)
        ).x;

        if (collider1.bounds.max.x < leftEdge)
        {
            EndRace($"{player2Name} won!!");
        }
        else if (collider2.bounds.max.x < leftEdge)
        {
            EndRace($"{player1Name} won!!");
        }
    }

    void EndRace(string message, bool reachedFinishLine = false, string recordName = "")
    {
        raceFinished = true;
        resultText.text = message;
        Debug.Log(message);

        if (reachedFinishLine)
        {
            if (bestTimeName == "" || bestTime == 0f || raceTime < bestTime)
            {
                bestTime = raceTime;
                bestTimeName = recordName;

                PlayerPrefs.SetFloat("RaceBestTime", bestTime);
                PlayerPrefs.SetString("RaceBestTimeName", bestTimeName);
                PlayerPrefs.Save();

                ShowBestTime();
            }

            StartCoroutine(StopAfterFinish());
        }
        else
        {
            StopRace();
        }
    }

    IEnumerator StopAfterFinish()
    {
        yield return new WaitForSeconds(2f);
        StopRace();
    }

    void StopRace()
    {
        Time.timeScale = 0f;
        rematchButton.SetActive(true);
    }

    public void RestartRace()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void ShowBestTime()
    {
        if (bestTime > 0f && bestTimeName != "")
        {
            highscoreText.text = $"Highscore: {bestTimeName} — {bestTime:0.00} s";
        }
        else
        {
            highscoreText.text = "Highscore: --";
        }
    }
    void Update()
{
    if (raceFinished || pausePanel == null) return;

    if (Input.GetKeyDown(KeyCode.Escape))
    {
        if (isPaused)
        {
            ResumeRace();
        }
        else
        {
            isPaused = true;
            pausePanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }
}

public void ResumeRace()
{
    isPaused = false;
    pausePanel.SetActive(false);
    Time.timeScale = 1f;
}

public void BackToMainMenu()
{
    Time.timeScale = 1f;
    SceneManager.LoadScene("MainMenu");
}
public float GetRaceSpeed()
{
    if (raceTime >= 34f)
    {
        float secondsInFinale = raceTime - 34f;
        float finaleSpeed = 6.5f + secondsInFinale * 0.35f;
        return Mathf.Min(finaleSpeed, 9f);
    }

    if (raceTime >= 22f) return 5f;
    if (raceTime >= 10f) return 4f;

    return 3f;
}
}