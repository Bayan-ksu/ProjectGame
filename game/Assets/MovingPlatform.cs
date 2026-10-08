using UnityEngine;
public class MovingPlatform : MonoBehaviour
{
    public float speed = 2f; public float distance = 3f;

private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        float x = Mathf.PingPong(Time.time * speed, distance);

        transform.position = startPosition + new Vector3(x, 0, 0);
    }
}
