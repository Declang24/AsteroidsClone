using UnityEngine;
using UnityEngine.UIElements;

public class ScreenWrap : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CameraUtil.CalculateDimensions();
    }

    private void Update()
    {
        Vector3 position = transform.position;

        if (position.x > CameraUtil.width / 2)
        {
            position.x -= CameraUtil.width;
        }
        else if (position.x < CameraUtil.width / -2)
        {
            position.x += CameraUtil.width;
        }

        if (position.y > CameraUtil.height / 2)
        {
            position.y -= CameraUtil.height;
        }
        else if (position.y < CameraUtil.height / -2)
        {
            position.y += CameraUtil.height;
        }

            transform.position = position;
    }
}
