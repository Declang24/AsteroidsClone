using UnityEngine;

public class AsteroidO : MonoBehaviour
{
    [SerializeField] private float spinValue = 80f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, 0, spinValue * Time.deltaTime);
    }
}
