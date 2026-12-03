using Unity.VisualScripting;
using UnityEngine;

public class DetectColision : MonoBehaviour
{
   private void OnTriggerEnter(Collider other)
    {
        Destroy(other.gameObject);
        Destroy(gameObject);
    }
}
