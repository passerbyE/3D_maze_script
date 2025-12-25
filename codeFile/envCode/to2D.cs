using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class to2D : MonoBehaviour
{
    private bool slide2DOn = false; // 是否啟用 2D 滑動模式
    private bool hasMovedTo2D = false; // 標記是否已經移動到2D位置
    private display display;
    public GameObject[] objectsToMove; // 要移動的物件陣列
    private Vector3[] originalPositions; // 保存原始位置
    

    // Start is called before the first frame update
    void Start()
    {
        display = this.GetComponent<display>();
        slide2DOn = display.slide2DOn;

        // 初始化儲存原始位置的陣列
        originalPositions = new Vector3[objectsToMove.Length];
        
        // 一次性保存所有物件的初始位置
        for (int i = 0; i < objectsToMove.Length; i++)
        {
            if (objectsToMove[i] != null)
            {
                originalPositions[i] = objectsToMove[i].transform.position;
                Debug.Log($"已記錄 {objectsToMove[i].name} 的原始位置: {originalPositions[i]}");
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        // 獲取最新狀態
        slide2DOn = display.slide2DOn;

        // 如果進入2D模式但尚未執行移動，則執行一次
        if (slide2DOn && !hasMovedTo2D)
        {
            MoveTo2D();
            hasMovedTo2D = true; // 標記為已執行
            Debug.Log("所有物件已移至2D位置");
        }
        // 如果退出2D模式，重設標記以便下次可以再次執行
        else if (!slide2DOn && hasMovedTo2D)
        {
            RestorePositions();
            hasMovedTo2D = false;
            Debug.Log("所有物件已恢復原始位置");
        }
    }

    // 移動物件到2D位置
    void MoveTo2D()
    {
        for (int i = 0; i < objectsToMove.Length; i++)
        {
            if (objectsToMove[i] != null)
            {
                objectsToMove[i].transform.position = new Vector3(
                    objectsToMove[i].transform.position.x,
                    objectsToMove[i].transform.position.y,
                    this.transform.position.z // 使用設定的Z座標
                );
                Debug.Log($"{objectsToMove[i].name} 已移至2D位置");
            }
        }
    }
    
    // 恢復所有物件原始位置
    void RestorePositions()
    {
        for (int i = 0; i < objectsToMove.Length; i++)
        {
            objectsToMove[i].transform.position = originalPositions[i];
        }
    }
}
