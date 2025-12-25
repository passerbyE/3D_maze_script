using System.Collections;
using UnityEngine.UI;
using UnityEngine;
using System.Collections.Generic; // 新增引用

public class toPosition : MonoBehaviour
{
    public GameObject trigger;
    public Vector3 targetPosition; // 目標位置
    public Image BlackScreenImage; // 黑色遮罩圖像
    public float fadeDuration = 1f; // 淡入淡出時間
    public float blackScreenDuration = 0.5f; // 黑屏持續時間
    public GameObject ObjectToTP; // 要傳送的物件
    public int gravityAngle = 0;

    // 觸發移動的條件
    private PlayerReaction playerReaction;
    private bool isTransitioning = false; // 是否正在進行傳送
    private bool isPlayerOnMovingPlatform = false; // 新增移動平台檢測
    private HashSet<Transform> objectsOnPlatform = new HashSet<Transform>(); // 儲存當前在平台上的物件

    void Start()
    {
        playerReaction = trigger.GetComponent<PlayerReaction>();
        
        // 確保黑屏圖像初始為透明
        if (BlackScreenImage != null)
            BlackScreenImage.color = new Color(0, 0, 0, 0);
    }

    // Update is called once per frame
    void Update()
    {
        // 如果玩家在移動平台上，暫時禁用傳送
        if (isPlayerOnMovingPlatform)
            return;
            
        if (playerReaction.isReacting)
        {
            // 開始移動到目標位置
            if (!isTransitioning)
            {
                StartCoroutine(TeleportToTarget());
            }
        }
    }
    IEnumerator TeleportToTarget()
    {
        if (isTransitioning) yield break; // 如果已經在進行傳送，則不再執行

        isTransitioning = true;
        Debug.Log("開始傳送到目標位置");

        // 等待畫面淡入黑色
        yield return StartCoroutine(FadeScreen(true, BlackScreenImage, fadeDuration));

        // 執行傳送
        ObjectToTP.transform.position = targetPosition;
        Debug.Log("傳送完成，玩家位置已更新");

        // 等待畫面淡出黑色
        yield return StartCoroutine(FadeScreen(false, BlackScreenImage, fadeDuration));

        isTransitioning = false;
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

    // 在玩家物體上添加以下方法，用於通知此腳本
    public void SetPlayerOnMovingPlatform(bool onPlatform)
    {
        isPlayerOnMovingPlatform = onPlatform;
        Debug.Log("玩家" + (onPlatform ? "正在" : "不在") + "移動平台上");
    }

    void OnCollisionEnter(Collision collision)
    {
        // 如果是玩家
        if (collision.gameObject.CompareTag("Player"))
        {
            // 添加到平台列表
            objectsOnPlatform.Add(collision.transform);
            
            // 通知所有傳送器玩家在平台上
            toPosition[] teleporters = FindObjectsOfType<toPosition>();
            foreach (toPosition teleporter in teleporters)
            {
                teleporter.SetPlayerOnMovingPlatform(true);
            }
            
            Debug.Log("玩家上了移動平台");
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // 從平台列表移除
            objectsOnPlatform.Remove(collision.transform);
            
            // 通知所有傳送器玩家離開了平台
            toPosition[] teleporters = FindObjectsOfType<toPosition>();
            foreach (toPosition teleporter in teleporters)
            {
                teleporter.SetPlayerOnMovingPlatform(false);
            }
            
            Debug.Log("玩家離開了移動平台");
        }
    }
}
