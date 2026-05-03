using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Player : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;
    private Vector2 movement;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Debug.Log("SCRIPT JALAN");
    }

    void Update()
    {
        Debug.Log("Horizontal: " + movement.x + " Vertical: " + movement.y);
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");

        movement = new Vector2(moveX, moveY).normalized;
    }

    void FixedUpdate()
    {
        rb.velocity = movement * speed;
    }

    void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 300, 20), "TEST");
    }
}