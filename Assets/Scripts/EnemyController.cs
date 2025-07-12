using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float speed = 2f;
    public float moveDistance = 0.5f;
    private float startX;

    void Start()
    {
        startX = transform.position.x;
    }

    void Update()
    {
        float offset = Mathf.PingPong(Time.time * speed, moveDistance * 2) - moveDistance;
        transform.position = new Vector3(startX + offset, transform.position.y, transform.position.z);
    }
}