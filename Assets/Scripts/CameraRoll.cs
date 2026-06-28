using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using Cinemachine;
using UnityEngine.Rendering.Universal;

public class CameraRoll : MonoBehaviour
{
    //[SerializeField] private CinemachineVirtualCameraBase cameraMain;
    //[SerializeField] private CinemachineVirtualCameraBase cameraDial;
    //[SerializeField] private CinemachineVirtualCameraBase cameraTable;
    [SerializeField] private Transform CameraTransform;
    [SerializeField] private float RollRightAngle = 5.0f;
    [SerializeField] private float RollRightSpeed = 5.0f;
    [SerializeField] private float RollForwardAngle = 5.0f;
    [SerializeField] private float RollForwardSpeed = 5.0f;
    void Update()
    {
        float targetRightRoll = 0;
        float targetForwardRoll = 0;

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        targetRightRoll = -horizontal * RollRightAngle;
        targetForwardRoll = vertical * RollForwardAngle;

        Quaternion targetRotation = Quaternion.Euler(targetForwardRoll, 0, targetRightRoll);
        CameraTransform.localRotation = Quaternion.Lerp(CameraTransform.localRotation, targetRotation, Time.deltaTime * RollRightSpeed);
    }

    public void ChangeDialCamera(bool isChange)
    {
        if(isChange)
        {
            //cameraMain.Priority = 0;
            //cameraDial.Priority = 5;
        }
        else
        {
            //cameraMain.Priority = 5;
            //cameraDial.Priority = 0;            
        }
    }
    public void ChangeTableCamera(bool isChange)
    {
        if(isChange)
        {
            //cameraMain.Priority = 0;
            //cameraTable.Priority = 5;
        }
        else
        {
            //cameraMain.Priority = 5;
            //cameraTable.Priority = 0;            
        }
    }
}