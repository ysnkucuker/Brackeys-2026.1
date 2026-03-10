using UnityEngine;

public class TurtleWander : MonoBehaviour
{
    public float speed = 2f;
    public float moveRadius = 6f;

    private Vector3 target;
    private Vector3 center;

    void Start()
    {
        center = transform.position;
        PickNewTarget();
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, target) < 0.3f)
        {
            PickNewTarget();
        }
    }

    void PickNewTarget()
    {
        Vector2 random = Random.insideUnitCircle * moveRadius;

        target = center + new Vector3(random.x, 0, random.y);
    }
}