using UnityEngine;

public class CursorTrail : MonoBehaviour
{
    private PlayerInput input;
    private Vector2 mousePos;
    private TrailRenderer trail;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        input = GetComponent<PlayerInput>();
        trail = GetComponent<TrailRenderer>();
        Debug.Log($"Initial mouse position: {input.Look.x}, {input.Look.y}");
    }

    // Update is called once per frame
    void Update()
    {
        mousePos = input.Look;
        MoveGOPos();
    }

    void MoveGOPos()
    {
        Vector2 newMousePos = Camera.main.ScreenToWorldPoint(mousePos);
        transform.position = newMousePos;
    }
}
