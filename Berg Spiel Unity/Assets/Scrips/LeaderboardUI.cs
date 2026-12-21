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

            var entries = new List<(string id, string name, int score)>();

            if (response.items != null)
            {
                foreach (var e in response.items)
                    entries.Add((e.member_id, e.player.name, e.score));
            }

            // Eigenen (evtl. veralteten) Eintrag durch den aktuellen ersetzen
            if (localScore > 0)
            {
                entries.RemoveAll(e => e.id == memberID);
                entries.Add((memberID, localName, localScore));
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

        LootLockerSDKManager.GetMemberRank(key, memberID, (response) =>
        {
            bool exists = response.success && response.rank > 0;
            ownRank.text = exists ? response.rank + "." : "-";
            ownName.text = exists ? response.player.name : "Noch keine Zeit";
            ownTime.text = exists ? FormatTime(response.score) : "--:--.---";
        });
    }

    private string FormatTime(int ms)
    {
        return $"{ms / 60000:00}:{ms / 1000 % 60:00}.{ms % 1000:000}";
    }
    public void SetOwnName(string playerName)
    {
        ownName.text = playerName;
    }
}