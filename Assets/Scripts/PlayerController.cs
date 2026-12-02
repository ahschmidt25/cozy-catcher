using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 8f;

    private float minX;
    private float maxX;

    void Start()
    {
        Camera cam = Camera.main;

        float halfScreenWidth = cam.orthographicSize * cam.aspect;

        float halfCupWidth = GetComponent<SpriteRenderer>().bounds.extents.x;

        minX = cam.transform.position.x - halfScreenWidth + halfCupWidth;
        maxX = cam.transform.position.x + halfScreenWidth - halfCupWidth;
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        float direction = 0f;

        if (keyboard.leftArrowKey.isPressed || keyboard.aKey.isPressed)
            direction -= 1f;
        if (keyboard.rightArrowKey.isPressed || keyboard.dKey.isPressed)
            direction += 1f;

        Vector3 pos = transform.position;
        pos.x += direction * moveSpeed * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        transform.position = pos;
    }
}