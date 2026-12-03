using Unity.VisualScripting;
using UnityEngine;

public class MoveForward : MonoBehaviour
{
    public int speed;
    public int topBound;
    public int bottomBound = -10;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
        
        if (transform.position.z > topBound)
        {
            Destroy(gameObject);
        }

        if (transform.position.z < bottomBound)
        {
            Destroy(gameObject);
            Debug.Log("Game Over");
        }
    }
}
