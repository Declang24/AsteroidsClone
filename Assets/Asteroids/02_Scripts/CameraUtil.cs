using UnityEditor;
using UnityEngine;

//Helper class for Camera Screen Wrap
public static class CameraUtil
{
    public static float height;
    public static float width;

    public static void CalculateDimensions()
    {
        Camera cam = Camera.main;

        height = 2 * cam.orthographicSize;
        width = height * cam.aspect;
    }

}
