using System.Collections;
using UnityEngine;

public class Gondelspwaner : MonoBehaviour
{

    
    public GameObject GondelPrefab;
    public GameObject Parent;
    public float SpawnRate;


    void Start()
    {
        StartCoroutine(SpawnGondelRoutine());
    }

    public IEnumerator SpawnGondelRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(SpawnRate);
            GameObject gondel = Instantiate(GondelPrefab, transform.position, Quaternion.identity);
            gondel.transform.parent = Parent.transform;
            gondel.SetActive(true);
        }
    }
    
}
