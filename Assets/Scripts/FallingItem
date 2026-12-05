using UnityEngine;

public class FallingItem : MonoBehaviour
{
    [SerializeField] private float fallSpeed = 3f;

    void Update()
    {
        transform.Translate(0f, -fallSpeed * Time.deltaTime, 0f);

        if (transform.position.y < -Camera.main.orthographicSize - 1f)
        {
            Destroy(gameObject);
        }
    }
}