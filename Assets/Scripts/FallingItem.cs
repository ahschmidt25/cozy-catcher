using UnityEngine;

public class FallingItem : MonoBehaviour
{
    [SerializeField] private float fallSpeed = 3f;
    [SerializeField] private int points = 1;
    [SerializeField] private bool isBad = false;

    void Update()
    {
        transform.Translate(0f, -fallSpeed * Time.deltaTime, 0f);

        if (transform.position.y < -Camera.main.orthographicSize - 1f)
        {
            Destroy(gameObject);
        }
    }

    public void SetBad(bool bad)
    {
        isBad = bad;
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (isBad)
            {
                GameManager.Instance.GameOver();
            }
            else
            {
                GameManager.Instance.AddScore(points);
            }

            Destroy(gameObject);
        }
    }
}