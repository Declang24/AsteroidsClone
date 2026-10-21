using UnityEngine;
using UnityEngine.Rendering.Universal;

public class CreateWrapCameras : MonoBehaviour
{
    private Vector3 widthOffset;
    private Vector3 heightOffset;
    [SerializeField] private Camera baseCam;
    [SerializeField] private Camera wrapCam;

    void Start()
    {
        if (baseCam != null)
        {
            //Width and heightOffset values (In start)
            widthOffset = new Vector3(0, 2 * baseCam.orthographicSize, 0);
            heightOffset = new Vector3(widthOffset.y * baseCam.aspect, 0, 0);
            //Debug.Log($"CameraUtil values - Height: {CameraUtil.height}, Width - {CameraUtil.width}");

            Camera camRight = CreateCamAtPos(widthOffset, "right");
            Camera camLeft = CreateCamAtPos(-widthOffset, "left");
            Camera camTop = CreateCamAtPos(heightOffset, "top");
            Camera camBottom = CreateCamAtPos(-heightOffset, "bottom");

            var cameraData = baseCam.GetUniversalAdditionalCameraData();
            cameraData.cameraStack.AddRange(new[] { camRight, camLeft, camTop, camBottom });
        }


    }

    Camera CreateCamAtPos(Vector3 v3Offset, string camSuffix)
    {
        Camera c = Instantiate(wrapCam, baseCam.transform.position + v3Offset, baseCam.transform.rotation);
        c.transform.parent = baseCam.transform;
        c.name = "Camera_" + camSuffix;
        return c;
    }
}
