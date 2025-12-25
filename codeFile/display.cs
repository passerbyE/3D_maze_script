using System.Collections;
using Cinemachine;
using UnityEngine;
using UnityEngine.UI;

public enum CameraMode
{
    Default,
    FreelookMain,
    DollyTrack,
    slide2D
    
}

public class display : MonoBehaviour
{
    public Camera mainCamera;     // 主攝影機（固定視角）
    public Camera FreelookCamera; // 副攝影機（自由視角）
    public GameObject FreelookCameraController;
    private bool switcher = true; // true 為預設模式，false 為自由視角模式
    public bool dollyTracking = false;


    // 將 DollyTrack 相關物件標記為可選
    [Header("DollyTrack - 可選")]
    public GameObject virtualCameraForDollyTracking;

    private playermovement playercontraller;
    private CinemachineFreeLook FCC;
    private CinemachineVirtualCamera VCFDT;
    public CameraMode currentMode = CameraMode.Default;
    private bool dollyTrackAvailable = false;

    [Header("display - 物件")]
    public Image blackScreenImage;
    public bool slide2DOn = false;
    // 新增一個變數來記錄前一幀的狀態
    private bool previousSlide2DOn = false;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        slide2DOn = false;
        // 檢查引用是否存在
        playercontraller = GetComponent<playermovement>();
        if (playercontraller == null)
            Debug.LogWarning("未找到 playermovement 組件");

        if (FreelookCameraController != null)
            FCC = FreelookCameraController.GetComponent<CinemachineFreeLook>();

        // 檢查 DollyTrack 是否可用
        if (virtualCameraForDollyTracking != null)
        {
            VCFDT = virtualCameraForDollyTracking.GetComponent<CinemachineVirtualCamera>();
            dollyTrackAvailable = VCFDT != null;
        }

        dollyTracking = false;
        // 初始設定為預設模式
        SetCameraMode(CameraMode.Default);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // 切換滑鼠鎖定狀態
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }


        // 處理攝影機切換按鍵輸入
        if (Input.GetKeyDown(KeyCode.V) && !slide2DOn)
        {
            switcher = !switcher;
            currentMode = switcher ? CameraMode.Default : CameraMode.FreelookMain;
            Debug.Log($"切換攝影機模式: {currentMode}");
        }

        // 檢測是否進入 dollyTracking 模式 (只在有 DollyTrack 的場景)
        if (dollyTrackAvailable && playercontraller != null)
        {
            dollyTracking = playercontraller.dollyEventActive;
            if (dollyTracking)
            {
                currentMode = CameraMode.DollyTrack;
            }
            else if (!dollyTracking && currentMode == CameraMode.DollyTrack)
            {
                // 如果從 dollyTracking 回到正常模式
                currentMode = switcher ? CameraMode.Default : CameraMode.FreelookMain;
            }
        }
        // 只有當狀態發生變化時才執行代碼
        if (slide2DOn != previousSlide2DOn)
        {
            if (slide2DOn)
            {
                currentMode = CameraMode.slide2D;
                Debug.Log("切換到 2D 模式 (只執行一次)");
            }
            else
            {
                currentMode = CameraMode.Default;
                Debug.Log("退出 2D 模式 (只執行一次)");
            }
            
            // 更新前一幀狀態
            previousSlide2DOn = slide2DOn;
        }
        
        // 根據當前模式設定攝影機
        SetCameraMode(currentMode);
    }

    // 設定攝影機模式

    void SetCameraMode(CameraMode mode)
    {
        // 首先檢查是否可以使用 DollyTrack 模式
        if (mode == CameraMode.DollyTrack && !dollyTrackAvailable)
        {
            mode = CameraMode.Default;
        }

        switch (mode)
        {
            case CameraMode.Default:
                // 預設模式：固定視角為主，左下角是自由視角

                if (FCC != null) FCC.enabled = true;
                if (VCFDT != null) VCFDT.enabled = false;
                mainCamera.orthographic = false; // 已經設定為透視投影
                // 主攝影機（固定視角）全屏
                if (mainCamera != null)
                {
                    mainCamera.rect = new Rect(0f, 0f, 1f, 1f);
                    mainCamera.depth = 0;
                }

                // 自由視角攝影機在左下角
                if (FreelookCamera != null)
                {
                    FreelookCamera.rect = new Rect(0.03f, 0.03f, 0.25f, 0.25f);
                    FreelookCamera.depth = 1;
                }
                break;

            case CameraMode.FreelookMain:
                // 自由視角模式：自由視角為主，左下角是固定視角
                if (FCC != null) FCC.enabled = true;
                if (VCFDT != null) VCFDT.enabled = false;
                mainCamera.orthographic = false;
                // 自由視角攝影機全屏
                if (FreelookCamera != null)
                {
                    FreelookCamera.rect = new Rect(0f, 0f, 1f, 1f);
                    FreelookCamera.depth = 0;
                }

                // 主攝影機（固定視角）在左下角
                if (mainCamera != null)
                {
                    mainCamera.rect = new Rect(0.03f, 0.03f, 0.25f, 0.25f);
                    mainCamera.depth = 1;
                }
                break;

            case CameraMode.DollyTrack:
                // Dolly Track 模式 (只在 dollyTrackAvailable 時有效)
                if (FCC != null) FCC.enabled = false;
                if (VCFDT != null) VCFDT.enabled = true;
                mainCamera.orthographic = false;
                // 自由視角攝影機全屏（作為 Dolly 輸出）
                if (FreelookCamera != null)
                {
                    FreelookCamera.rect = new Rect(0f, 0f, 1f, 1f);
                    FreelookCamera.depth = 1;
                }

                // 設定 Dolly 路徑位置
                if (VCFDT != null)
                {
                    var dolly = VCFDT.GetCinemachineComponent<CinemachineTrackedDolly>();
                    if (dolly != null)
                    {
                        dolly.m_PathPosition = 2;
                    }
                }
                break;
            case CameraMode.slide2D:
                StartCoroutine(FadeScreen(false, blackScreenImage, 1f)); // 淡出黑色
                if (FCC != null) FCC.enabled = false;
                if (VCFDT != null) VCFDT.enabled = false;

                if (mainCamera != null)
                {
                    mainCamera.orthographic = true; // 已經設定為正交投影
                    mainCamera.rect = new Rect(0f, 0f, 1f, 1f);
                    mainCamera.depth = 1;
                    FreelookCamera.depth = 0;
                }
                break;
        }
    }

    IEnumerator FadeScreen(bool fadeToBlack, Image fadeImage, float fadeDuration = 1f)
    {
        if (fadeImage == null) yield break;

        float elapsedTime = 0f;
        Color currentColor = fadeImage.color;
        float startAlpha = currentColor.a;
        float targetAlpha = fadeToBlack ? 1f : 0f; // true = 淡入黑色，false = 淡出到透明

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float newAlpha = Mathf.Lerp(startAlpha, targetAlpha, elapsedTime / fadeDuration);
            fadeImage.color = new Color(0, 0, 0, newAlpha);
            yield return null;
        }

        fadeImage.color = new Color(0, 0, 0, targetAlpha);
    }

    void OnTriggerEnter(Collider other)
    {
        if (blackScreenImage != null && other.CompareTag("slide2DTrigger") && slide2DOn == false)
        {
            slide2DOn = true; // 啟用 2D 模式
            Debug.Log("進入 2D 模式");
        }
        if (blackScreenImage != null && other.CompareTag("slide2DTriggerExit") && slide2DOn == true)
        {
            slide2DOn = false; // 退出 2D 模式
            Debug.Log("退出 2D 模式");
        }
    }
    void OnCollisionEnter(Collision other)
    {        
        
        if (blackScreenImage != null && other.gameObject.CompareTag("slide2DTrigger") && slide2DOn == false)
        {
            slide2DOn = true; // 啟用 2D 模式
            Debug.Log("進入 2D 模式");
        }
        if (blackScreenImage != null && other.gameObject.CompareTag("slide2DTriggerExit") && slide2DOn == true)
        {
            slide2DOn = false; // 退出 2D 模式
            Debug.Log("退出 2D 模式");
        }
    }
}
