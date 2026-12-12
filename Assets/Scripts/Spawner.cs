using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject itemPrefab;
    [SerializeField] private Sprite[] itemSprites;
    [SerializeField] private float spawnInterval = 1f;
    [SerializeField] private float edgePadding = 0.5f;
    [SerializeField] private Sprite[] badSprites;
    [SerializeField, Range(0f, 1f)] private float badChance = 0.2f;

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
            bool isBad = badSprites.Length > 0 && Random.value < badChance;
            Sprite[] pool = isBad ? badSprites : itemSprites;

            int index = Random.Range(0, pool.Length);
            item.GetComponent<SpriteRenderer>().sprite = pool[index];
            item.GetComponent<FallingItem>().SetBad(isBad);
        }
    }
}