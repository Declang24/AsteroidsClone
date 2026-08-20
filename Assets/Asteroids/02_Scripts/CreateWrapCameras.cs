using UnityEngine;
using UnityEngine.Rendering.Universal;

public class CreateWrapCameras : MonoBehaviour
{
    private Vector3 width = new Vector3(CameraUtil.width, 0, 0);
    private Vector3 height = new Vector3(0, CameraUtil.height, 0);
    [SerializeField] private Camera baseCam;
    [SerializeField] private Camera wrapCam;

    void Start()
    {
        Camera camRight = CreateCamAtPos(width, "right");
        Camera camLeft = CreateCamAtPos(-width, "left");
        Camera camTop = CreateCamAtPos(height, "top");
        Camera camBottom = CreateCamAtPos(-height, "bottom");

        var cameraData = baseCam.GetUniversalAdditionalCameraData();
        cameraData.cameraStack.AddRange(new[] { camRight, camLeft, camTop, camBottom });
    }

    Camera CreateCamAtPos(Vector3 v3Offset, string camSuffix)
    {
        Camera c = Instantiate(wrapCam, baseCam.transform.position + v3Offset, baseCam.transform.rotation);
        c.transform.parent = baseCam.transform;
        c.name = "Camera_" + camSuffix;
        return c;
    }
}
