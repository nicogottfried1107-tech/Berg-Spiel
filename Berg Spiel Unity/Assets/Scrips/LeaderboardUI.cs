using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;
using LootLocker.Requests;

public class LeaderboardUI : MonoBehaviour
{
    [Header("Top 5")]
    public TMP_Text rankColumn;
    public TMP_Text nameColumn;
    public TMP_Text timeColumn;

    [Header("Eigene Platzierung")]
    public TMP_Text ownRank;
    public TMP_Text ownName;
    public TMP_Text ownTime;

    private static string localName;
    private static int localScore;

    private string currentName = "";

    public void SetLocalResult(string playerName, int score)
    {
        localName = playerName;
        localScore = score;
    }

    public void Refresh(string key, string memberID)
    {
        LootLockerSDKManager.GetScoreList(key, 5, 0, (response) =>
        {
            if (!response.success)
            {
                Debug.LogError("Liste nicht geladen: " + response.errorData);
                return;
            }

            var entries = new List<(string name, int score)>();

            if (response.items != null)
            {
                foreach (var e in response.items)
                    entries.Add((e.member_id, e.score));
            }

            // Zuletzt gesendeten Eintrag ergänzen, falls die Liste noch veraltet ist
            if (localScore > 0 && !string.IsNullOrEmpty(localName))
            {
                entries.RemoveAll(e => e.name == localName);
                entries.Add((localName, localScore));
            }

            var top = entries.OrderBy(e => e.score).Take(5).ToList();
            string ranks = "", names = "", times = "";

            for (int i = 0; i < 5; i++)
            {
                bool exists = i < top.Count;
                ranks += (i + 1) + ".\n";
                names += (exists ? top[i].name : "---") + "\n";
                times += (exists ? FormatTime(top[i].score) : "--:--.---") + "\n";
            }

            rankColumn.text = ranks;
            nameColumn.text = names;
            timeColumn.text = times;
        });

        // Ohne Namen gibt es keinen eigenen Eintrag
        if (string.IsNullOrEmpty(memberID))
            return;

        LootLockerSDKManager.GetMemberRank(key, memberID, (response) =>
        {
            // Name wurde inzwischen geändert: Antwort ignorieren
            if (memberID != currentName)
                return;

            bool exists = response.success && response.rank > 0;
            ownRank.text = exists ? response.rank + "." : "-";
            ownName.text = memberID;
            ownTime.text = exists ? FormatTime(response.score) : "--:--.---";
        });
    }

    private string FormatTime(int ms)
    {
        return $"{ms / 60000:00}:{ms / 1000 % 60:00}.{ms % 1000:000}";
    }

    public void SetOwnName(string playerName)
    {
        currentName = playerName;
        ownName.text = playerName;
        ownRank.text = "";
        ownTime.text = "";
    }
}