using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class doorOpen : MonoBehaviour
{
    [Header("移動設定")]
    public Vector3[] transPositions;
    public float moveSpeed = 1.0f;    // 移動速度
    public float smoothTime = 0.5f;   // 平滑移動時間
    
    [Header("觸發相關物件")]
    public GameObject trigger;
    public GameObject door;

    private PlayerReaction playerReaction;
    private int prograss = 0; // 進度計數器
    private bool isMoving = false;    // 是否正在移動
    private Vector3 velocity = Vector3.zero; // 用於 SmoothDamp
    
    void Start()
    {
        if (trigger != null)
            playerReaction = trigger.GetComponent<PlayerReaction>();
            
        if (door == null)
            door = this.gameObject;   // 如果未指定門，就使用自身
    }

    void Update()
    {
        // 根據 PlayerReaction 檢測玩家互動，觸發移動
        if (playerReaction != null && playerReaction.isReacting && !isMoving)
        {
            // 玩家互動時，移動到下一個位置
            MoveToNextPosition();
        }
    }

    // 移動到下一個位置
    public void MoveToNextPosition()
    {
        if (prograss < transPositions.Length && !isMoving)
        {
            StartCoroutine(MoveToPosition(door, transPositions[prograss], moveSpeed));
            if (prograss < transPositions.Length - 1)prograss++;  // 增加進度計數
            else prograss--;
            
        }
    }
    
    // 協程：平滑移動物件到指定位置
    IEnumerator MoveToPosition(GameObject objectToMove, Vector3 targetPosition, float speed)
    {
        isMoving = true;
        
        // 使用 SmoothDamp 移動 (最平滑的效果)
        while (Vector3.Distance(objectToMove.transform.position, targetPosition) > 0.01f)
        {
            objectToMove.transform.position = Vector3.SmoothDamp(
                objectToMove.transform.position, 
                targetPosition, 
                ref velocity, 
                smoothTime
            );
            yield return null;
        }
        
        // 確保最終位置精確
        objectToMove.transform.position = targetPosition;
        isMoving = false;
    }
}
