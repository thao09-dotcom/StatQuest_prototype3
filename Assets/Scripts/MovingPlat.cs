using UnityEngine;

public class VerticalMovingPlatform : MonoBehaviour
{
    public float topPoint = 2f;      // how high it goes (relative to start)
    public float bottomPoint = -2f;  // how low it goes (relative to start)
    public float speed = 2f;

    private Vector3 startPos;
    private Vector3 targetPos;

    void Start()
    {
        startPos = transform.position;
        targetPos = startPos + new Vector3(0, topPoint, 0);
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPos) < 0.05f)
        {
            // Flip direction
            if (targetPos == startPos + new Vector3(0, topPoint, 0))
                targetPos = startPos + new Vector3(0, bottomPoint, 0);
            else
                targetPos = startPos + new Vector3(0, topPoint, 0);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
            collision.collider.transform.SetParent(transform);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
            collision.collider.transform.SetParent(null);
    }

}
