using UnityEngine;

public class CursorTrail : MonoBehaviour
{
    private PlayerInput input;
    private TrailRenderer trail;
    private Vector2 mousePos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        input = GetComponent<PlayerInput>();
        trail = GetComponent<TrailRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        mousePos = input.Look;
        Debug.Log(mousePos);
        MoveGOPos();
    }

    void MoveGOPos()
    {
        Vector2 newMousePos = Camera.main.ScreenToWorldPoint(mousePos);
        transform.position = newMousePos;
    }

    private void OnDisable()
    {
        trail.Clear();
    }
}
