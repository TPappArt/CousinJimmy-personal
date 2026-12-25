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

    private const float sceneView = 60f;                        // degrees, from top to bottom
    private const float fightWidth = 0.36f, menuWidth = 0.32f;  // half of what is in view, one metre ahead
    private const float shopLook = -1.54f, outfitLook = -0.55f; // metres above the chest
    private float fittedAspect;

    private void Awake()
    {
        Instance = this;
        bulletTransposer = ReturnCameraByType(CameraType.BulletCamera).GetCinemachineComponent<CinemachineOrbitalTransposer>();
    }

    // A tall phone shows less of the sides, and then somebody at the edge of a fight could not be
    // seen or hit. So the cameras open up until a fixed width fits.
    private void Update()
    {
        if (Mathf.Approximately(fittedAspect, MainCamera.aspect))
            return;

        fittedAspect = MainCamera.aspect;

        foreach (CinemachineVirtualCamera view in allGameCameras)
        {
            float halfWidth = view == ReturnCameraByType(CameraType.GameplayCamera) ? fightWidth : menuWidth;
            float halfHeight = Mathf.Max(halfWidth / fittedAspect, Mathf.Tan(sceneView * 0.5f * Mathf.Deg2Rad));
            view.m_Lens.FieldOfView = Mathf.Atan(halfHeight) * 2f * Mathf.Rad2Deg;
        }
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

    /// <summary>In the shop Jimmy stands high up, above the shelves. The outfits need less room.</summary>
    public void OnClothesCamera(bool isShop)
    {
        CinemachineComposer composer = ReturnCameraByType(CameraType.ClothesCamera).GetCinemachineComponent<CinemachineComposer>();
        composer.m_TrackedObjectOffset.y = isShop ? shopLook : outfitLook;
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
