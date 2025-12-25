using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// 可序列化的場景資訊類
[System.Serializable]
public class SceneMG
{
    public string sceneName;        // 場景名稱
    [Tooltip("每個場景可以設置獨特的參數")]
    public Vector3 spawnPosition;   // 該場景的玩家生成點
}

public class SceneController : MonoBehaviour
{
    [Header("場景設定")]
    public SceneMG[] sceneInfos;     // 場景資訊陣列
    public int currentSceneIndex = 0;
    
    [Header("傳送設定")]
    public float transitionDelay = 2.0f;  // 切換前等待時間
    
    // 需要觀察的玩家物件 (但不會保留它)
    private GameObject targetPlayer;
    private playermovement playerMovement;
    private bool isTransitioning = false;

    void Start()
    {
        // 找到玩家物件
        targetPlayer = GameObject.FindGameObjectWithTag("Player");
        if (targetPlayer != null)
        {
            playerMovement = targetPlayer.GetComponent<playermovement>();
        }
    }
    
    void Update()
    {
        // 如果沒找到玩家，嘗試重新尋找
        if (targetPlayer == null)
        {
            targetPlayer = GameObject.FindGameObjectWithTag("Player");
            if (targetPlayer != null)
            {
                playerMovement = targetPlayer.GetComponent<playermovement>();
            }
            return;
        }
        
        // 檢查玩家是否觸發了傳送
        if (playerMovement != null && playerMovement.dollyEventActive && !isTransitioning)
        {
            StartCoroutine(LoadNextScene());
        }
    }
    
    // 簡單的場景切換協程，不保留任何物件
    IEnumerator LoadNextScene()
    {
        isTransitioning = true;
        
        // 等待傳送動畫播放
        yield return new WaitForSeconds(transitionDelay);
        
        // 計算下一個場景索引
        int nextSceneIndex = currentSceneIndex + 1;
        if (nextSceneIndex >= sceneInfos.Length)
        {
            Debug.Log("已是最後一個場景，不進行切換");
            isTransitioning = false;
            playerMovement.dollyEventActive = false;
            yield break;
        }
        
        // 簡單直接切換場景，不保留任何物件
        currentSceneIndex = nextSceneIndex;
        Debug.Log($"切換至場景: {sceneInfos[currentSceneIndex].sceneName}");
        SceneManager.LoadScene(sceneInfos[currentSceneIndex].sceneName);
        
        // 場景切換後，isTransitioning 會被重置因為物件會被重新建立
    }
    
    // 公開方法，可以手動觸發場景切換
    public void LoadScene(int index)
    {
        if (index >= 0 && index < sceneInfos.Length && !isTransitioning)
        {
            currentSceneIndex = index;
            SceneManager.LoadScene(sceneInfos[index].sceneName);
        }
    }
}