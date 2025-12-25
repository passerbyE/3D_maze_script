using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerReaction : MonoBehaviour
{
    public bool isReacting = false;
    public TextMeshPro INFObox;
    public float radius = 2f;
    public LayerMask playerLayerMask;
    
    private bool _isPlayerInRange = false;
    private float infoAlpha = 0f;
    public float appearingSpeed = 2f;

    void Update()
    {
        // 檢測玩家是否在範圍內
        _isPlayerInRange = Physics.CheckSphere(transform.position, radius, playerLayerMask);
        
        // 處理提示UI的顯示/隱藏
        HandleInfoVisibility();


        // 只有當玩家在範圍內且按下F鍵時觸發反應
        if (_isPlayerInRange && Input.GetKeyDown(KeyCode.F))
        {
            isReacting = true;
            // 可以添加其他反應邏輯...
        }
        else
        {
            isReacting = false;
        }
    }
    
    void HandleInfoVisibility()
    {
        if (INFObox == null) return;

        // 根據玩家是否在範圍內來淡入/淡出提示
        if (_isPlayerInRange)
        {
            infoAlpha = Mathf.Min(1f, infoAlpha + Time.deltaTime * appearingSpeed);
            INFObox.color = new Color(1, 1, 1, infoAlpha);
            INFObox.text = "press F";
        }
        else if (infoAlpha > 0f)
        {
            infoAlpha = Mathf.Max(0f, infoAlpha - Time.deltaTime * appearingSpeed);
            INFObox.color = new Color(1, 1, 1, infoAlpha);
        }

        
        
    }
    
    // 用於可視化互動範圍
    void OnDrawGizmos()
    {
        Gizmos.color = Physics.CheckSphere(transform.position, this.radius, playerLayerMask) ? Color.green : Color.red;
        Gizmos.DrawWireSphere(transform.position, this.radius);
    }
}
