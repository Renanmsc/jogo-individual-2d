using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public float speed;
    public AudioSource audio_coletavel;
    public bool canMove = true;

    private Vector2 movement;

    void Update()
    {
        if (!canMove)
        {
            movement = Vector2.zero;
            return;
        }

        float moveHorizontal = Input.GetAxisRaw("Horizontal");
        float moveVertical = Input.GetAxisRaw("Vertical");

        movement = new Vector2(moveHorizontal, moveVertical).normalized;
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Coletavel")
        {
            audio_coletavel.Play();
            GameController.Collect();
            Destroy(other.gameObject);
        }
    }
}