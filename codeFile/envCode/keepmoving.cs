using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class keepmoving : MonoBehaviour
{
    [Header("移動設定")]
    public Vector3[] pathPositions;   // 路徑位置陣列
    public float moveSpeed = 1.0f;    // 移動速度
    public float smoothTime = 0.5f;   // 平滑移動時間
    public bool startOnAwake = true;  // 是否在啟動時就開始移動
    
    
    [Header("移動物件")]
    public GameObject movingObject;   // 要移動的物件
    
    [Header("跟隨設定")]
    public bool carryObjects = true;  // 是否讓角色跟著平台移動
    
    private int currentIndex = 0;     // 當前位置索引
    private bool movingForward = true; // 是否向前移動
    private bool isMoving = false;    // 是否正在移動
    private Vector3 velocity = Vector3.zero; // 用於 SmoothDamp
    private Vector3 previousPosition;  // 上一幀的位置
    private List<Transform> objectsOnPlatform = new List<Transform>(); // 站在平台上的物體
    
    void Start()
    {
        if (movingObject == null)
            movingObject = this.gameObject;  // 如果未指定，使用自身
            
        // 確認有路徑點
        if (pathPositions == null || pathPositions.Length < 2)
        {
            Debug.LogWarning("需要至少兩個路徑點才能來回移動!");
            return;
        }
        
        // 記錄初始位置
        previousPosition = movingObject.transform.position;
        
        // 設定初始位置
        if (startOnAwake)
        {
            // 開始自動移動
            StartCoroutine(ContinuousMovement());
        }
    }
    
    void FixedUpdate()
    {
        if (carryObjects && isMoving)
        {
            // 計算平台移動的位移量
            Vector3 positionDelta = movingObject.transform.position - previousPosition;
            
            if (positionDelta.magnitude > 0.0001f) // 避免微小移動造成抖動
            {
                // 移動所有站在平台上的物體
                foreach (Transform obj in objectsOnPlatform)
                {
                    if (obj != null)
                        obj.position += positionDelta;
                }
            }
            
            // 更新前一幀位置
            previousPosition = movingObject.transform.position;
        }
    }
    
    // 檢測物體站上平台
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // 添加到平台列表
            objectsOnPlatform.Add(collision.transform);
            
            // 向玩家移動腳本發送訊息
            playermovement playerMove = collision.gameObject.GetComponent<playermovement>();
            if (playerMove != null)
            {
                playerMove.isOnMovingPlatform = true;
                Debug.Log("通知 playermovement：玩家站上移動平台");
            }
        }
    }
    
    // 檢測物體離開平台
    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // 從平台列表移除
            objectsOnPlatform.Remove(collision.transform);
            
            // 通知玩家移動腳本
            playermovement playerMove = collision.gameObject.GetComponent<playermovement>();
            if (playerMove != null)
            {
                playerMove.isOnMovingPlatform = false;
                Debug.Log("通知 playermovement：玩家離開移動平台");
            }
        }
    }
    
    // 持續來回移動的協程
    IEnumerator ContinuousMovement()
    {
        // 先設定初始位置
        movingObject.transform.position = pathPositions[0];
        currentIndex = 0;
        previousPosition = movingObject.transform.position;
        
        // 無窮迴圈，持續移動
        while (true)
        {
            // 計算下一個目標位置索引
            if (movingForward)
            {
                currentIndex++;
                if (currentIndex >= pathPositions.Length)
                {
                    currentIndex = pathPositions.Length - 2;
                    movingForward = false;
                }
            }
            else
            {
                currentIndex--;
                if (currentIndex < 0)
                {
                    currentIndex = 1;
                    movingForward = true;
                }
            }
            
            // 移動到目標位置
            Vector3 targetPosition = pathPositions[currentIndex];
            
            // 使用 SmoothDamp 平滑移動
            isMoving = true;
            while (Vector3.Distance(movingObject.transform.position, targetPosition) > 0.01f)
            {
                movingObject.transform.position = Vector3.SmoothDamp(
                    movingObject.transform.position, 
                    targetPosition, 
                    ref velocity, 
                    smoothTime
                );
                yield return null;
            }
            
            // 確保正確到達目標位置
            movingObject.transform.position = targetPosition;
            previousPosition = movingObject.transform.position;
            
            // 可選的短暫停頓
            yield return new WaitForSeconds(0.1f);
        }
    }
    
    // 停止移動 (如果需要的話)
    public void StopMoving()
    {
        StopAllCoroutines();
        isMoving = false;
    }
    
    // 重新開始移動 (如果需要的話)
    public void StartMoving()
    {
        if (!isMoving)
        {
            StartCoroutine(ContinuousMovement());
        }
    }
}