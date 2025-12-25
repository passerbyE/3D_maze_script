using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class camera : MonoBehaviour
{
    public GameObject player; // 參考玩家物件
    public float delay = 5f;
    public Vector3 offset = new Vector3(0, 1, -5); // 攝影機與玩家的距離
    public float rotationSpeed = 5f; // 平滑旋轉速度
    public float collisionBuffer = 0.5f; // 碰撞緩衝距離
    private playermovement playerMovement; // 參考玩家物件的腳本
    public display display;
    private int offsetUP;
    public float delayon2D = 5f;

    void Start()
    {
        playerMovement = player.GetComponent<playermovement>();
        transform.position = player.transform.position + offset;
        transform.rotation = Quaternion.Euler(0, 0, playerMovement.gravityAngle);
    }

    void Update()
    {
        if (display.slide2DOn)
        {
            switch (playerMovement.gravityAngle)
            {
                case 0:
                    offset = new Vector3(0, 3, -5);
                    break;
                case 90:
                    offset = new Vector3(-3, 0, -5);
                    break;
                case 180:
                    offset = new Vector3(0, -3, -5);
                    break;
                case 270:
                    offset = new Vector3(3, 0, -5);
                    break;
                case 360:
                    offset = new Vector3(0, 3, -5);
                    break;
            }
        }
        else
        {
            switch (playerMovement.gravityAngle)
            {
                case 0:
                    offset = new Vector3(0, 1, -5);
                    break;
                case 90:
                    offset = new Vector3(-1, 0, -5);
                    break;
                case 180:
                    offset = new Vector3(0, -1, -5);
                    break;
                case 270:
                    offset = new Vector3(1, 0, -5);
                    break;
                case 360:
                    offset = new Vector3(0, 1, -5);
                    break;
            }
        }

        // 計算目標攝影機位置
            Vector3 desiredPosition = player.transform.position + offset;

        // 射線檢測
        RaycastHit hit;
        if (Physics.Raycast(player.transform.position, desiredPosition - player.transform.position, out hit, offset.magnitude))
        {
            // 如果射線檢測到障礙物，將攝影機位置設置在障礙物前面
            desiredPosition = hit.point - (desiredPosition - player.transform.position).normalized * collisionBuffer;
        }

        // 平滑移動攝影機到目標位置
        transform.position = display.slide2DOn ? Vector3.Lerp(transform.position, desiredPosition, Time.deltaTime * delay / delayon2D) : Vector3.Lerp(transform.position, desiredPosition, Time.deltaTime * delay);

        Quaternion targetRotation = quaternion.identity;
        // 計算目標旋轉
        if (!display.slide2DOn)
        {
            targetRotation = Quaternion.LookRotation(player.transform.position - transform.position);
        }
        
        // 緩速旋轉 Z 軸
        Quaternion currentRotation = transform.rotation;
        Quaternion zRotation = Quaternion.Euler(0, 0, playerMovement.gravityAngle);
        Quaternion finalRotation = Quaternion.Slerp(currentRotation, targetRotation * zRotation, Time.deltaTime * rotationSpeed);

        // 更新攝影機旋轉
        transform.rotation = finalRotation;
    }
}
