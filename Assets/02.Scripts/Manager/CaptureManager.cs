using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.UI;

public enum Grade
{
    Normal,
    UnCommon,
    Rare,
    Legend
}

public enum Size
{
    POT64,
    POT128,
    POT256,
    POT512,
    POT1024
}

public class CaptureManager : MonoBehaviour
{
    public Camera cam;
    public RenderTexture rt;
    public Image bg;

    public Grade grade;
    public Size size;

    public GameObject[] objs;
    public int nowCount;

    [Header("Light Control")]
    public Light captureLight;
    public Vector3 lightOffset = new Vector3(2f, 3f, 2f);
    public bool lightFollowCamera = false;

    [Header("Camera Control")]
    public Transform captureRoot;
    public Transform target;          // 회전 기준 (캡처 대상)
    public float currentDistance = 3f;        // 카메라 거리
    public float minDistance = 1f;
    public float maxDistance = 6f;

    public float rotateSpeed = 180f;   // 회전 속도
    public float zoomSpeed = 2f;

    [Header("Vertical Rotation")]
    public float minPitch = -30f;   // 아래 제한
    public float maxPitch = 60f;    // 위 제한

    [Header("Capture Base View")]
    public float baseYaw;
    public float basePitch;
    public float baseDistance;

    private float currentYaw;
    private float currentPitch;

    private void Start()
    {
        cam = Camera.main;
        SettingColor();
        SettingSize();
    }
    private void Update()
    {
        HandleZoom();
        HandleRotation();
    }
    private void LateUpdate()
    {
        UpdateLight();
    }

    public void CreatePngImage()
    {
        StartCoroutine(CaptureImage());
    }

    public void AllCreate()
    {
        SaveCurrentViewBase();
        StartCoroutine(AllCaptureImage());
    }

    void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) < 0.0001f)
            return;

        currentDistance -= scroll * zoomSpeed;
        currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);

        UpdateCameraPosition();
    }

    void HandleRotation()
    {
        if (!Input.GetMouseButton(0)) // 좌클릭 드래그
            return;

        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        currentYaw += mouseX * rotateSpeed * Time.deltaTime;
        currentPitch -= mouseY * rotateSpeed * Time.deltaTime;

        currentPitch = Mathf.Clamp(currentPitch, minPitch, maxPitch);

        UpdateCameraPosition();
    }

    void UpdateCameraPosition()
    {
        if (target == null)
            return;

        Quaternion rot = Quaternion.Euler(currentPitch, currentYaw, 0f);
        Vector3 dir = rot * Vector3.back;

        cam.transform.position = target.position + dir * currentDistance;
        cam.transform.LookAt(target.position);
    }

    void UpdateLight()
    {
        if(captureLight == null || target == null) return;

        captureLight.type = LightType.Directional;
        captureLight.shadows = LightShadows.None;

        if (lightFollowCamera)
        {
            captureLight.transform.position = cam.transform.position + cam.transform.rotation * lightOffset;
        }
        else
        {
            captureLight.transform.position = target.position + lightOffset;
        }

        captureLight.transform.LookAt(target.position);
    }

    public void SaveCurrentViewBase()
    {
        baseYaw = currentYaw;
        basePitch = currentPitch;
        baseDistance = currentDistance;
    }
    IEnumerator CaptureImage()
    {
        yield return null;

        Texture2D tex = new Texture2D(rt.width, rt.height, TextureFormat.ARGB32, false, true);
        RenderTexture.active = rt;
        tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);

        yield return null;

        var data = tex.EncodeToPNG();
        string name = "Thumbnail";
        string extention = ".png";
        string path = Application.persistentDataPath + "/Thumbnail/";

        Debug.Log(path);

        if(!Directory.Exists(path)) Directory.CreateDirectory(path);

        File.WriteAllBytes(path + name + extention, data);

        yield return null;
    }

    IEnumerator AllCaptureImage()
    {
        while(nowCount < objs.Length)
        {
            var pivot = new GameObject("CapurePivot");
            pivot.transform.position = captureRoot.position;

            var nowObj = Instantiate(objs[nowCount].gameObject);
            nowObj.transform.localPosition = Vector3.zero;
            nowObj.transform.localRotation = Quaternion.identity;
            nowObj.transform.localScale = Vector3.one;

            target = nowObj.transform;

            currentYaw = baseYaw;
            currentPitch = basePitch;
            currentDistance = baseDistance;

            UpdateCameraPosition();
            UpdateLight();

            yield return null;
            yield return new WaitForEndOfFrame();

            Texture2D tex = new Texture2D(rt.width, rt.height, TextureFormat.ARGB32, false, true);
            RenderTexture.active = rt;
            tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            tex.Apply();

            yield return null;

            var data = tex.EncodeToPNG();
            string name = $"Thumbnail_{objs[nowCount].gameObject.name}";
            string extention = ".png";
            string path = Application.persistentDataPath + "/Thumbnail/";

            Debug.Log(path);

            if (!Directory.Exists(path)) Directory.CreateDirectory(path);

            File.WriteAllBytes(path + name + extention, data);

            yield return null;
            DestroyImmediate(nowObj);
            nowCount++;

            yield return null;
        }
    }

    void SettingColor()
    {
        switch (grade)
        {
              case Grade.Normal:
                  cam.backgroundColor = Color.white;
                  break;
              case Grade.UnCommon:
                  cam.backgroundColor = Color.green;
                  break;
              case Grade.Rare:
                  cam.backgroundColor = Color.blue;
                  break;
              case Grade.Legend:
                  cam.backgroundColor = Color.yellow;
                  break;
              default:
                  break;
        }
    }

    void SettingSize()
    {
        switch (size)
        {
            case Size.POT64:
                rt.width = 64;
                rt.height = 64;
                break;
            case Size.POT128:
                rt.width = 128;
                rt.height = 128;
                break;
            case Size.POT256:
                rt.width = 256;
                rt.height = 256;
                break;
            case Size.POT512:
                rt.width = 512;
                rt.height = 512;
                break;
            case Size.POT1024:
                rt.width = 1024;
                rt.height = 1024;
                break;
            default:
                break;
        }
    }
}
