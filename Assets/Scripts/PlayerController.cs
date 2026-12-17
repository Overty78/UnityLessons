using UnityEngine;

public class PlayerController : MonoBehaviour
{ 
    public int jumpForce = 10;
    public float gravityModifier;
    public bool isOnGround = true;

    private Rigidbody playerRigidbody;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRigidbody = GetComponent<Rigidbody>();
        //Physics.gravity = Physics.gravity * gravityModifier;
        Physics.gravity *= gravityModifier;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isOnGround == true)
        {
            playerRigidbody.AddForce(Vector3.up*jumpForce,ForceMode.Impulse);
            isOnGround = false;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out Ground ground))
        {
           isOnGround = true;
        }
    }
}
