using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamPlanar : MonoBehaviour
{
    public RenderTexture planarTexture;

    void LateUpdate()
    {
        transform.position = new Vector3(Camera.main.transform.position.x, -Camera.main.transform.position.y, Camera.main.transform.position.z);
        transform.rotation = Quaternion.Euler(-Camera.main.transform.eulerAngles.x, Camera.main.transform.eulerAngles.y, 0);

        planarTexture.Release();
        planarTexture.width = Mathf.RoundToInt(Camera.main.pixelWidth);
        planarTexture.height = Mathf.RoundToInt(Camera.main.pixelHeight);
    }
}
