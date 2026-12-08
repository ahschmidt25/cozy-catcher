using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject itemPrefab;
    [SerializeField] private Sprite[] itemSprites;
    [SerializeField] private float spawnInterval = 1f;
    [SerializeField] private float edgePadding = 0.5f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnItem();
        }
    }

    void SpawnItem()
    {
        Camera cam = Camera.main;
        float halfWidth = cam.orthographicSize * cam.aspect - edgePadding;
        float x = Random.Range(-halfWidth, halfWidth);
        float y = cam.orthographicSize + 1f;

        GameObject item = Instantiate(itemPrefab, new Vector3(x, y, 0f), Quaternion.identity);

        if (itemSprites.Length > 0)
        {
            int index = Random.Range(0, itemSprites.Length);
            item.GetComponent<SpriteRenderer>().sprite = itemSprites[index];
        }
    }
}