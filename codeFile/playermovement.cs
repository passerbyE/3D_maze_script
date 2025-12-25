using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class playermovement : MonoBehaviour
{
    public GameObject SceneMG;
    public float speed = 5f;
    public float jumpForce = 2.5f;
    public int gravityAngle = 0;
    public GameObject Camera; // 這是用來參考攝影機的物件
    public Vector3 point; // 碰撞檢測的點
    public GameObject bar;
    public float speedofpowerBarS = 1f; // 能量條的速度
    public bool dollyEventActive = false; // 是否啟用 Dolly Tracking 事件
    public bool gravityChangingEnable = true; // 是否啟用重力改變功能
    public bool isOnMovingPlatform = false; // 是否在移動平台上

    private float powerBar;
    private GameObject player;
    private SpriteRenderer spr;
    private Rigidbody rb;
    private Vector3 gravityDirection;
    private Image barimage;
    private Animator ani;

    private AudioSource change_SoundEffect;
    public Vector3 sponderPosition;

    private int gaForeSpawner = 0;
    private scenManager scene;

    //display相關
    private bool slide2DOn; // 是否啟用 2D 滑動模式
    private display display;


    void Start()
    {
        display = this.GetComponent<display>(); 
        player = this.gameObject;
        spr = this.GetComponent<SpriteRenderer>();
        rb = this.GetComponent<Rigidbody>();
        ani = this.GetComponent<Animator>();
        ani.SetInteger("WalkWithRotaionSetting", 100);
        scene = SceneMG.GetComponent<scenManager>();
        if (bar != null)
            barimage = bar.GetComponent<Image>();
        else
            Debug.LogError("bar 尚未指派！");
        Camera.transform.rotation = Quaternion.Euler(0, 0, gravityAngle); // 設定攝影機的旋轉角度
        powerBar = 1;

        change_SoundEffect = this.GetComponent<AudioSource>();
        change_SoundEffect.Stop(); // 播放音效

        sponderPosition = player.transform.position; // 記錄玩家的初始位置
        transform.position = scene.sceneInfos[scene.sceneIndex].playerSpawnPosition; // 設定玩家的初始位置
        UpdateGravityAndRotation(scene.sceneInfos[scene.sceneIndex].gravityAngle, gravityChangingEnable); // 更新重力方向和玩家旋轉
        Debug.Log("index:" + scene.sceneIndex + " pos:" + scene.sceneInfos[scene.sceneIndex].playerSpawnPosition);
    }

    // Update is called once per frame
    void Update()
    {
        
        //相機碰撞
        Physics.Raycast(transform.position, -(transform.position - Camera.transform.position).normalized, out RaycastHit hitcam, maxDistance: Math.Abs(Vector3.Distance(transform.position, Camera.transform.position))); // 碰撞檢測
        Debug.DrawLine(this.transform.position, this.transform.position + -(transform.position - Camera.transform.position).normalized * Math.Abs(Vector3.Distance(transform.position, Camera.transform.position)), Color.red); // 碰撞檢測可視化
        if (hitcam.collider != null) // 如果攝影機與玩家之間有碰撞
        {
            // 如果攝影機與玩家之間有碰撞，則將攝影機位置設置為碰撞點
            point = hitcam.point;
        }
        else point = Vector3.zero; // 如果沒有碰撞，則將點設置為零


        slide2DOn = display.slide2DOn; // 從 display 組件獲取 2D 滑動模式的狀態
        if (Input.GetKey(KeyCode.W) && !slide2DOn) player.transform.position += player.transform.rotation * new Vector3(0, 0, 1) * Time.deltaTime * speed;
        if (Input.GetKey(KeyCode.A)) player.transform.position += player.transform.rotation * new Vector3(-1, 0, 0) * Time.deltaTime * speed;
        if (Input.GetKey(KeyCode.S) && !slide2DOn) player.transform.position += player.transform.rotation * new Vector3(0, 0, -1) * Time.deltaTime * speed;
        if (Input.GetKey(KeyCode.D)) player.transform.position += player.transform.rotation * new Vector3(1, 0, 0) * Time.deltaTime * speed;

        Physics.Raycast(player.transform.position, Quaternion.Euler(0, 0, gravityAngle) * Vector3.down, out RaycastHit hit, maxDistance: 1f); // 碰撞檢測
        Debug.DrawLine(player.transform.position, player.transform.position + Quaternion.Euler(0, 0, gravityAngle) * Vector3.down * 1f, Color.green); // 碰撞檢測可視化
        if (Input.GetKeyDown(KeyCode.Space) && hit.collider != null) rb.AddForce(Quaternion.Euler(0, 0, gravityAngle) * Vector3.up * jumpForce, ForceMode.Impulse); //跳躍
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name); //重置場景
            gravityAngle = 0; // 重置重力角度
            UpdateGravityAndRotation(gravityAngle, gravityChangingEnable);
        }       //animation

        if (Input.GetKey(KeyCode.D))
        {
            spr.flipX = false;
            ani.SetInteger("WalkWithRotaionSetting", 90);
        }
        else if (Input.GetKey(KeyCode.A))
        {
            spr.flipX = true;
            ani.SetInteger("WalkWithRotaionSetting", 90);
        }
        else if (Input.GetKey(KeyCode.S))
        {
            ani.SetInteger("WalkWithRotaionSetting", 0);
        }
        else if (Input.GetKey(KeyCode.W))
        {
            ani.SetInteger("WalkWithRotaionSetting", 180);
        }
        else
        {
            ani.SetInteger("WalkWithRotaionSetting", 100);
        }



        if (powerBar == 1)
        {
            //重力翻轉
            if (Input.GetKeyDown(KeyCode.E) && !slide2DOn && !isOnMovingPlatform)
            {
                gravityAngle += 90; // 每次按下右鍵，角度減少 90 度
                if (gravityAngle >= 360) gravityAngle -= 360; // 確保角度在 -360 到 0 度之間
                // 更新重力方向
                UpdateGravityAndRotation(gravityAngle, gravityChangingEnable);
                powerBar = 0; // 重置能量條
                change_SoundEffect.Play(); // 播放音效
            }
            if (Input.GetKeyDown(KeyCode.Q) && !slide2DOn && !isOnMovingPlatform)
            {
                gravityAngle -= 90; // 每次按下左鍵，角度+ 90 度
                if (gravityAngle <= 0) gravityAngle += 360; // 確保角度在 360 到 0 度之間
                // 更新重力方向
                UpdateGravityAndRotation(gravityAngle, gravityChangingEnable); // 更新重力方向和玩家旋轉
                powerBar = 0; // 重置能量條
                change_SoundEffect.Play(); // 播放音效
            }

        }
        //回負能量
        if (powerBar < 1)
        {
            powerBar += Time.deltaTime * speedofpowerBarS; // 能量條增加
            if (powerBar > 1) powerBar = 1; // 確保能量條不會超過 1
            if (barimage != null)
                barimage.fillAmount = powerBar / 1; // 更新能量條的顯示
            else
                Debug.LogWarning("barimage 尚未初始化！");
        }


        //放慢時間
        if (Input.GetKey(KeyCode.LeftShift))
        {
            Time.timeScale = 0.5f; // 時間減速
        }
        else Time.timeScale = 1f;



    }


    //function
    public void UpdateGravityAndRotation(int angle, bool inable)
    {
        if(!inable) return; // 如果不啟用，則直接返回
        Quaternion rotaion = player.transform.localRotation; // 取得當前角色的旋轉角度
        gravityAngle = angle; // 更新重力角度

        Vector3 world = rotaion.eulerAngles - Quaternion.identity.eulerAngles; // 計算世界座標
        gravityDirection = Quaternion.Euler(0, 0, gravityAngle) * Vector3.down; // 使用角色的旋轉計算重力方向
        player.transform.rotation = Quaternion.Euler(0, 0, gravityAngle);
        Physics.gravity = gravityDirection * 9.81f; // 更新物理重力

    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("envLimit"))
        {
            player.transform.position = sponderPosition; // 重置玩家位置
            rb.velocity = Vector3.zero; // 順便重置速度，避免飛出去後還一直飛
            UpdateGravityAndRotation(gaForeSpawner, true); // 更新重力角度
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("portal"))
        {
            dollyEventActive = true; // 停止 Dolly Tracking 事件
            Debug.Log("Dolly Tracking 事件已開始");
        }
        else dollyEventActive = false; // 恢復 Dolly Tracking 事件

        if (other.CompareTag("spawner"))
        {
            gaForeSpawner = gravityAngle;
            sponderPosition = other.gameObject.transform.position; // 更新玩家的重生位置
            
        }
    }

}