using UnityEngine;
using TMPro;
using Unity.VisualScripting;

public class timmer : MonoBehaviour
{
    public string[] sceneTimmerEnable;
    public static float instance;
    public TextMeshPro timmerText;
    void Start()
    {
        timmerText = this.GetComponent<TextMeshPro>();
    }

    // Update is called once per frame
    void Update()
    {
        instance += Time.deltaTime;
        Debug.Log(instance);
        float second = (int)(instance * 10);
        second = second / 10f;
        
        string displayTest = (second * 10) % 10 == 0 ? second.ToString() + ".0" : second.ToString();
        timmerText.text = displayTest + "s";
    }
}
