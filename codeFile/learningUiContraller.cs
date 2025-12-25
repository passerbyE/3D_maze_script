using UnityEngine;
using TMPro;

public class learningUiContraller : MonoBehaviour
{
    // Start is called before the first frame update
    public TextMeshProUGUI displayUI;

    public bool w, a, s, d, jp, gravity, viewmode , viewSize= false;
    public float apperaingSpeed = 0.5f; // 控制文字出現的速度
    private float addtion = 0f;

    private int staps = 0;

    private float T = 0f; // 用於計時學習完成後的等待時間
    private bool activate = true; // 控制是否顯示學習提示

    void Start()
    {
        addtion = 0f; // 初始化透明度
        displayUI.color = new Color(1f, 1f, 1f, 0f);
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W)) w = true;
        if (Input.GetKeyDown(KeyCode.A)) a = true;
        if (Input.GetKeyDown(KeyCode.S)) s = true;
        if (Input.GetKeyDown(KeyCode.D)) d = true;
        if(Input.GetAxis("Mouse ScrollWheel") != 0f) viewSize = true; // 滾輪縮放視角
        if (Input.GetKeyDown(KeyCode.Space)) jp = true;
        if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Q)) gravity = true;
        if (Input.GetKeyDown(KeyCode.V)) viewmode = true;

        if (activate)
        {
            switch (staps)
            {
                case 0:
                    if (!(w && a && s && d))
                    {
                        displayUI.text = "HOLD WASD TO MOVE";
                        appearText(displayUI, true);
                    }
                    else if (w && a && s && d)
                    {
                        appearText(displayUI, false);
                        if (displayUI.color.a <= 0f) staps++; // 如果文字透明度小於等於0，則進入下一步
                    }
                    break;


                case 1:
                    if (!jp)
                    {
                        displayUI.text = "PRESS SPACE TO JUMP";
                        appearText(displayUI, true);
                    }
                    else if (jp)
                    {
                        appearText(displayUI, false);
                        if (displayUI.color.a <= 0f) staps++; // 如果文字透明度小於等於0，則進入下一步
                    }
                    break;


                case 2:
                    if (!gravity)
                    {
                        displayUI.text = "PRESS Q,E TO change gravity";
                        appearText(displayUI, true);
                    }
                    else if (gravity)
                    {
                        appearText(displayUI, false);
                        if (displayUI.color.a <= 0f) staps++; // 如果文字透明度小於等於0，則進入下一步
                    }
                    break;

                case 3:
                    if (!viewmode)
                    {
                        displayUI.text = "PRESS V TO change view mode";
                        appearText(displayUI, true);
                    }
                    else if (viewmode)
                    {
                        appearText(displayUI, false);
                        if (displayUI.color.a <= 0f) staps++; // 如果文字透明度小於等於0，則進入下一步
                    }
                    break;

                case 4:
                    if (!viewSize)
                    {
                        displayUI.text = "SCROLL MOUSE WHEEL TO change view size";
                        appearText(displayUI, true);
                    }
                    else if (viewSize)
                    {
                        appearText(displayUI, false);
                        if (displayUI.color.a <= 0f)
                        {
                            staps++; // 如果文字透明度小於等於0，則進入下一步
                            T = Time.time; // 記錄當前時間
                        }
                    }
                    break;

                case 5:
                    displayUI.text = "LEARNING COMPLETE GOOD LUCK!";
                    appearText(displayUI, true);

                    if ((Time.time - T) > 5f) staps++;
                    break;

                case 6:
                    appearText(displayUI, false);
                    if (displayUI.color.a >= 1f) activate = false; // 停止顯示文字wd
                    break; // 完成學習後不再顯示任何文字

                default:
                    break;
            }
        }
        
        




    }

    void appearText(TextMeshProUGUI text, bool mode)
    {
        switch (mode)
        {
            case true:
                text.color = new Color(1f, 1f, 1f, addtion += Time.deltaTime * apperaingSpeed);
                if (addtion >= 1f) addtion = 1f; // 確保透明度不會大於1
                break;
            case false:
                text.color = new Color(1f, 1f, 1f, addtion -= Time.deltaTime * apperaingSpeed);
                if (addtion <= 0f) addtion = 0f; // 確保透明度不會小於0
                break;

        }

    }
    
    

}
