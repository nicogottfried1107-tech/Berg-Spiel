using UnityEngine;
using TMPro;
using LootLocker.Requests;

 public class LeaderMenu : MonoBehaviour
{
     public LeaderboardUI leaderboardUI;
    public string leaderboardKey = "default";   // Key des GENERIC Leaderboards
    public int timeMs;   // Zeit in Millisekunden

    private bool sessionReady = false;

    // Der Name ist der Identifier des Eintrags
    private string CurrentName = "dieter";

    //  private void Start()
    // {
        // leaderboardUI.SetOwnName(CurrentName);
        

        // Die Session dient nur noch dem Zugriff auf die API
        // LootLockerSDKManager.StartGuestSession((response) =>
        // {
            // if (!response.success)
            // {
                // Debug.LogError("Session fehlgeschlagen: " + response.errorData);
                // return;
            // }

            // sessionReady = true;
            // leaderboardUI.Refresh(leaderboardKey, CurrentName);
        // });
    }

    // Mit dem Button verbinden
    