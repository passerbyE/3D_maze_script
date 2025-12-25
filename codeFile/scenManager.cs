using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[Serializable]
public class ScenemanagerClass
{
    public string sceneName;
    public Vector3 playerSpawnPosition;
    public int gravityAngle;
}

public class scenManager : MonoBehaviour
{
    private  ScenemanagerClass[] savedSceneInfos;
    private int savedSceneIndex = 0;
    private  bool isInitialized = false;
    
    public ScenemanagerClass[] sceneInfos;
    public int sceneIndex = 0;
    
    // 動畫相關設定
    public float animationDuration = 3.0f;
    public float fadeDuration = 1.0f;
    
    // 淡入淡出 UI
    public Image fadeImage;
    
    private bool isTransitioning = false;
    private GameObject playerObject;
    private playermovement pm;

    void Awake()
    {
        // 獲取當前場景的名稱
        string currentSceneName = SceneManager.GetActiveScene().name;
        Debug.Log($"當前場景: {currentSceneName}");
        
        // 如果已經初始化過，使用保存的場景陣列
        if (isInitialized)
        {
            sceneInfos = savedSceneInfos;
        }
        // 否則，保存當前設定的場景資料
        else
        {
            savedSceneInfos = sceneInfos;
            isInitialized = true;
        }
        
        // 根據當前場景名稱尋找對應索引
        bool foundScene = false;
        for (int i = 0; i < sceneInfos.Length; i++)
        {
            if (sceneInfos[i].sceneName == currentSceneName)
            {
                // 找到當前場景，更新索引
                savedSceneIndex = i;
                sceneIndex = i;
                foundScene = true;
                Debug.Log($"找到當前場景在陣列中的索引: {i}");
                break;
            }
        }
        
        // 如果沒找到，發出警告
        if (!foundScene)
        {
            Debug.LogWarning($"無法在 sceneInfos 中找到 '{currentSceneName}' 場景，使用預設索引: {savedSceneIndex}");
        }
        
        // 確保一開始畫面是黑的
        if (fadeImage != null)
            fadeImage.color = new Color(0, 0, 0, 1f); // 一開始是全黑的
    }
    
    void Start()
    {
        FindPlayer();
        
        // 遊戲開始/新場景載入時從黑到亮的淡入效果
        StartCoroutine(FadeScreen(false)); // false = 從黑到透明
    }
    
    // 尋找場景中的玩家
    void FindPlayer()
    {
        // 找到標記為 "Player" 的玩家物件
        playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            pm = playerObject.GetComponent<playermovement>();
            if (pm == null)
            {
                Debug.LogWarning("找到玩家但無法取得 playermovement 組件");
            }
        }
        else
        {
            Debug.LogWarning("未找到玩家物件，請確保玩家標記為 'Player'");
        }
    }

    void Update()
    {
        // 如果找不到玩家，嘗試重新尋找
        if (playerObject == null || pm == null)
        {
            FindPlayer();
            return;
        }
        
        // 檢查玩家是否觸發了傳送
        if (pm != null && pm.dollyEventActive && !isTransitioning)
        {
            StartCoroutine(TransitionToNewScene());
        }
    }
    
    IEnumerator TransitionToNewScene()
    {
        isTransitioning = true;
        
        // 1. 等待 dollytrack 動畫播放完畢
        yield return new WaitForSeconds(animationDuration);
        
        // 2. 畫面變暗效果 (進入傳送門後變暗)
        yield return StartCoroutine(FadeScreen(true)); // true = 淡入黑色
        
        // 3. 停用玩家控制
        if (pm != null)
            pm.enabled = false;
        
        // 4. 切換場景 (新場景的 Start 方法會處理從暗到亮的效果)
        if (savedSceneIndex + 1 < sceneInfos.Length)
        {
            Debug.Log("Scenemanager Start 方法被調用");
            savedSceneIndex++;
            string nextSceneName = sceneInfos[savedSceneIndex].sceneName;
            
            Debug.Log($"嘗試載入場景: {nextSceneName}，索引: {savedSceneIndex}");
            
            // 檢查場景是否存在
            if (Application.CanStreamedLevelBeLoaded(nextSceneName))
            {
                SceneManager.LoadScene(nextSceneName);
            }
            else
            {
                Debug.LogError($"無法載入場景: {nextSceneName} - 場景可能不存在或未添加到 Build Settings");
                isTransitioning = false;
                // 恢復玩家控制
                if (pm != null)
                {
                    pm.dollyEventActive = false;
                    pm.enabled = true;
                }
                yield return StartCoroutine(FadeScreen(false));
            }
        }
        else
        {
            // 最後一個場景，恢復玩家控制並淡入
            if (pm != null)
            {
                pm.dollyEventActive = false;
                pm.enabled = true;
            }
            
            yield return StartCoroutine(FadeScreen(false)); // 從黑回到透明
            isTransitioning = false;
        }
    }
    
    // 控制畫面淡入淡出
    IEnumerator FadeScreen(bool fadeToBlack)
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
}
