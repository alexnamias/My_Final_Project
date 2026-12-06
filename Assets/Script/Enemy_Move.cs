using UnityEngine;

public class Enemy_Move : MonoBehaviour
{
    public Rigidbody2D RBE;
    public float Speed = 2;
    public float PatrolDistance = 3;
    private Vector2 StartPosition;
    private int Direction = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RBE = GetComponent<Rigidbody2D>();
        StartPosition = transform.position;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        RBE.linearVelocity = new Vector2(Speed * Direction, RBE.linearVelocity.y);

        if (transform.position.x >= StartPosition.x + PatrolDistance)
        {
            Direction = -1;
        }

        else if (transform.position.x <= StartPosition.x - PatrolDistance)
        {
            Direction = 1;
        }

        transform.localScale = new Vector3(Direction, 1, 1);
    }
}
