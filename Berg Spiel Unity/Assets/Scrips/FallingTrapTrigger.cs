using System.Collections;
using UnityEngine;

public class FallingTrapTrigger : MonoBehaviour
{
    [Header("Spikes (leer lassen = automatisch alle aus dem Eltern-Objekt)")]
    public FallingSpike[] spikes;

    [Header("Timing")]
    public float startDelay = 1.5f;          // Verzögerung nach dem Auslösen
    public float delayBetweenSpikes = 0.4f;  // Abstand zwischen den einzelnen Spikes

    private bool triggered = false;

    void Awake()
    {
        if ((spikes == null || spikes.Length == 0) && transform.parent != null)
        {
            spikes = transform.parent.GetComponentsInChildren<FallingSpike>();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;

        triggered = true;
        StartCoroutine(DropRoutine());
    }

    private IEnumerator DropRoutine()
    {
        yield return new WaitForSeconds(startDelay);

        foreach (FallingSpike spike in spikes)
        {
            if (spike != null)
            {
                spike.Drop();
            }
            yield return new WaitForSeconds(delayBetweenSpikes);
        }
    }
}
