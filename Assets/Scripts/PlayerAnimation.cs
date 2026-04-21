using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private Animator anim;
    private SpriteRenderer sr;

    void Start()
    {
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");

        bool isMoving = h != 0;
        anim.SetBool("isMoving", isMoving);

        // Vira o personagem
        if (h != 0)
        {
            sr.flipX = h < 0;
        }
    }
}