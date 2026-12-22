using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public Obstacle obstacle;
    public int spawnPositionX;
    public float delayTime;
    public float repeatTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       InvokeRepeating(nameof(SpawnObstacle),delayTime,repeatTime);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void SpawnObstacle()
    {
        Instantiate(obstacle,new Vector3(spawnPositionX,0,0),obstacle.transform.rotation);
    }
}
