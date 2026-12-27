using UnityEngine;
using TMPro;
using LootLocker.Requests;

public class LeaderController : MonoBehaviour
{
    public GameTimer gameTimer;
    public TMP_InputField NameInput;
    public LeaderboardUI leaderboardUI;
    public string leaderboardKey = "default";   // Key des GENERIC Leaderboards
    public int timeMs;   // Zeit in Millisekunden

    private bool sessionReady = false;

    // Der Name ist der Identifier des Eintrags
    private string CurrentName => NameInput.text.Trim();

    private void Start()
    {
        leaderboardUI.SetOwnName(CurrentName);
        NameInput.onValueChanged.AddListener(text => leaderboardUI.SetOwnName(text.Trim()));

        // Die Session dient nur noch dem Zugriff auf die API
        LootLockerSDKManager.StartGuestSession((response) =>
        {
            if (!response.success)
            {
                Debug.LogError("Session fehlgeschlagen: " + response.errorData);
                return;
            }

            sessionReady = true;
            leaderboardUI.Refresh(leaderboardKey, CurrentName);
        });
    }

    // Mit dem Button verbinden
    public void SubmitScore()
    {
        string playerName = CurrentName;

        if (!sessionReady)
        {
            Debug.LogWarning("Session ist nicht bereit.");
            return;
        }
        if (playerName.Length == 0)
        {
            Debug.LogWarning("Name ist leer.");
            return;
        }
        if (gameTimer == null)
        {
            Debug.LogWarning("GameTimer ist nicht zugewiesen.");
            return;
        }

        timeMs = Mathf.RoundToInt(gameTimer.getFinalTime());

        if (timeMs <= 0)
        {
            Debug.LogWarning("Keine gültige Zeit: " + timeMs);
            return;
        }

        // Gleicher Name = gleicher Eintrag, neuer Name = neuer Eintrag
        LootLockerSDKManager.SubmitScore(playerName, timeMs, leaderboardKey, (response) =>
        {
            if (!response.success)
            {
                Debug.LogError("Zeit nicht gesendet: " + response.errorData);
                return;
            }

            Debug.Log($"Gesendet: {timeMs} ms, gespeichert: {response.score} ms, Platz {response.rank}");
            leaderboardUI.SetLocalResult(playerName, response.score);
            leaderboardUI.Refresh(leaderboardKey, playerName);
        });
    }
}