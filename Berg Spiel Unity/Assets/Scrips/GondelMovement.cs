using UnityEngine;

public class GondelMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject[] directionPoints;
    public int pointIndex = 1;
    public float velocity;
    public float timeSinceLastPoint;
    public float length;
    Vector3 goal;
    Vector3 start;
    public float duration;


    void Start()
    {
        Vector3 start  = directionPoints[pointIndex-1].transform.position;
        Vector3 goal = directionPoints[pointIndex].transform.position;
        float length = Vector3.Distance(start, goal);
        float duration = length / velocity;
        timeSinceLastPoint = 0;
    }

    // Update is called once per frame
    void Update()
    {
        timeSinceLastPoint += Time.deltaTime;
        if(timeSinceLastPoint >= duration)
        {
            if (pointIndex+1 >= directionPoints.Length)
            {
                Destroy(gameObject);
            }
            pointIndex++;
            
            start = directionPoints[pointIndex - 1].transform.position;
            goal = directionPoints[pointIndex].transform.position;
            length = Vector3.Distance(start, goal);
            duration = length / velocity;
            timeSinceLastPoint = 0;
        }
        gameObject.transform.position = start + (goal - start) * (timeSinceLastPoint / duration);
        
    }
}
