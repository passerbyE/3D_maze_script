using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class freelookcam : MonoBehaviour
{
    public float viewspeed = 30f; 
    public float roll;
    private CinemachineFreeLook cam;
    // Start is called before the first frame update
    void Start()
    {
        cam = this.GetComponent<CinemachineFreeLook>();
    }

    // Update is called once per frame
    void Update()
    {
        roll = Input.GetAxis("Mouse ScrollWheel") * viewspeed;
        cam.m_Lens.FieldOfView -= roll; // 滾輪縮放
        cam.m_Lens.FieldOfView = Mathf.Clamp(cam.m_Lens.FieldOfView, 10f, 85f); // 限制縮放範圍
        
    }
}
