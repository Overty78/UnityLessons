using UnityEditor.Animations;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] animal;
    

    public float spawnPositionZ = 20;
    public float spawnRangeX = 10;
    public float delayTime = 2;
    public float repeatRate = 2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating(nameof(SpawnRandomAnimal),delayTime, repeatRate);
    }

    // Update is called once per frame
    void Update()
    {
        
    }     

    private void SpawnRandomAnimal()
    {
        float spawnPositionX = Random.Range(-spawnRangeX,spawnRangeX);
        Vector3 spawnPosition = new Vector3( spawnPositionX,0,spawnPositionZ);
        int spawnAnimalIndex = Random.Range(0,animal.Length);
        Instantiate(animal[spawnAnimalIndex],spawnPosition,animal[spawnAnimalIndex].transform.rotation);
    }
}


       
    
