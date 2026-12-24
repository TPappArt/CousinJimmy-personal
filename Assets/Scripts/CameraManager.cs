using System.Collections;
using UnityEngine;
using Cinemachine;

public class CameraManager : MonoBehaviour
{
    private enum CameraType { StartWinCamera, GameplayCamera, BulletCamera, ClothesCamera }
    public static CameraManager Instance;

    public Camera MainCamera;
    [SerializeField] private CinemachineVirtualCamera[] allGameCameras;
    [SerializeField] private CinemachineVirtualCamera playerCamera;
    [SerializeField] private Transform followTransformAfterDeath;
    [SerializeField] private CinemachineVirtualCamera bulletCamera;

    private CinemachineOrbitalTransposer bulletTransposer;
    private float bulletCameraTrans;

    private void Awake()
    {
        Instance = this;
        bulletTransposer = ReturnCameraByType(CameraType.BulletCamera).GetCinemachineComponent<CinemachineOrbitalTransposer>();
    }

    private CinemachineVirtualCamera ReturnCameraByType(CameraType type)
    {
        switch(type)
        {
            case CameraType.StartWinCamera:
                return allGameCameras[0];
            case CameraType.GameplayCamera:
                return allGameCameras[1];
            case CameraType.BulletCamera:
                return allGameCameras[2];
            case CameraType.ClothesCamera:
                return allGameCameras[3];
        }

        return null;
    }

    private void OnChangeCameraPriority(CameraType type)
    {
        for(int i = 0; i < allGameCameras.Length; ++i)
        {
            allGameCameras[i].Priority = 0;
        }

        ReturnCameraByType(type).Priority = 1;
    }

    public void OnStartGameCamera()
    {
        OnChangeCameraPriority(CameraType.GameplayCamera);
    }

    public void OnClothesCamera()
    {
        OnChangeCameraPriority(CameraType.ClothesCamera);
    }

    public void OnMenuWinCamera()
    {
        OnChangeCameraPriority(CameraType.StartWinCamera);
    }

    public void OnDeathCamera()
    {
        ReturnCameraByType(CameraType.GameplayCamera).Follow = followTransformAfterDeath;
        ReturnCameraByType(CameraType.GameplayCamera).LookAt = followTransformAfterDeath;

        ReturnCameraByType(CameraType.GameplayCamera).AddCinemachineComponent<CinemachineHardLookAt>();
    }

    public void OnBulletTime(Transform targetForCamera, bool startTransitioning)
    {
        bulletCamera.Follow = targetForCamera;
        bulletCamera.LookAt = targetForCamera;

        if(startTransitioning)
            StartCoroutine(OnBulletTimeCo());
    }

    private IEnumerator OnBulletTimeCo()
    {
        OnChangeCameraPriority(CameraType.BulletCamera);

        bulletCameraTrans = 0f;

        while(bulletCameraTrans < 1f)
        {
            bulletCameraTrans += Time.deltaTime * 3f;
            bulletTransposer.m_Heading.m_Bias = Mathf.Lerp(-160, -20, bulletCameraTrans);
            yield return null;
        }

        OnChangeCameraPriority(CameraType.GameplayCamera);

        yield return null;
    }
}
