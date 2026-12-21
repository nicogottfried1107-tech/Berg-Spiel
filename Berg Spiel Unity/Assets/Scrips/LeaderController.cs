using UnityEngine;
using TMPro;
using LootLocker.Requests;
using System.Collections;

public class LeaderController : MonoBehaviour
{
    public GameTimer gameTimer;
    public TMP_InputField NameInput;
    public LeaderboardUI leaderboardUI;
    public string leaderboardKey = "default";
    public int timeMs;   // Zeit in Millisekunden

    private static string playerCode;
    private string memberID;
    private bool sessionReady = false;

    private void Start()
    {
        leaderboardUI.SetOwnName(NameInput.text.Trim());
        NameInput.onValueChanged.AddListener(text => leaderboardUI.SetOwnName(text.Trim()));

        if (string.IsNullOrEmpty(playerCode))
            playerCode = System.Guid.NewGuid().ToString();

        LootLockerSDKManager.StartGuestSession(playerCode, (response) =>
        {
            if (!response.success)
            {
                Debug.LogError("Session fehlgeschlagen: " + response.errorData);
                return;
            }

            memberID = response.player_id.ToString();
            sessionReady = true;
            leaderboardUI.Refresh(leaderboardKey, memberID);
        });
    }

    // Aus deinem Spiel aufrufen, wenn der Lauf beendet ist
    

    // Mit dem Button verbinden
    public void SubmitScore()
    {
        string playerName = NameInput.text.Trim();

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

        // ab hier bleibt alles wie bisher (SetPlayerName, SubmitScore, Refresh)

        LootLockerSDKManager.SetPlayerName(playerName, (nameResponse) =>
        {
            if (!nameResponse.success)
            {
                Debug.LogError("Name nicht gespeichert: " + nameResponse.errorData);
                return;
            }

            LootLockerSDKManager.SubmitScore(memberID, timeMs, leaderboardKey, (response) =>
            {
                if (!response.success)
                {
                    Debug.LogError("Zeit nicht gesendet: " + response.errorData);
                    return;
                }

                Debug.Log($"Gesendet: {timeMs} ms, gespeichert: {response.score} ms, Platz {response.rank}");
                leaderboardUI.SetLocalResult(playerName, response.score);
                leaderboardUI.Refresh(leaderboardKey, memberID);
                
            });
        });
    }

   
}