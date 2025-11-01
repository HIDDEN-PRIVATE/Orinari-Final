using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class MouseLook : MonoBehaviour
{
    public Camera frontcam;
    public Camera rightcam;
    public Camera backcam;
    public Camera leftcam;
    public PlayerController pcon;
    private Camera cam;

    // Update is called once per frame
    void Update()
    {
        CamSet();
        AngleChange();
    }

    

    private void AngleChange()
    {
        Camera.main.transform.position = Vector3.MoveTowards(transform.position,cam.transform.position, Time.deltaTime*10);
        Camera.main.transform.rotation = Quaternion.RotateTowards(transform.rotation, cam.transform.rotation, Time.deltaTime*140);
    }

    private void CamSet()
    {
        if (pcon.rotation == 0)
        {
            cam = frontcam;
        }
        else if (pcon.rotation == 1)
        {
            cam = rightcam;
        }
        else if (pcon.rotation == 2)
        {
            cam  = backcam;
        }
        else if (pcon.rotation == 3)
        {
            cam  = leftcam;
        }
    }
}
