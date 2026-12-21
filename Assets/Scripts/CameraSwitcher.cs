
using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    public Camera[] cameras;
    private int currentCamera = 0;

    void Start()
    {
        if (cameras == null || cameras.Length == 0)
        {
            Debug.LogError("No cameras assigned!");
            return;
        }

        SetCamera(0);
    }

    public void NextCamera()
    {
        if (cameras == null || cameras.Length == 0)
            return;

        currentCamera = (currentCamera + 1) % cameras.Length;
        SetCamera(currentCamera);
    }

    public void SetCamera(int index)
    {
        if (cameras == null || index < 0 ||
            index >= cameras.Length)
            return;

        currentCamera = index;

        for (int i = 0; i < cameras.Length; i++)
        {
            if (cameras[i] != null)
                cameras[i].enabled = (i == currentCamera);
        }
    }
}
