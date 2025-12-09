using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class CameraManager : SingletonMonoBehaviour<CameraManager>
{
    [Header("Camera Settings")]
    [SerializeField] private CinemachineVirtualCamera BallCamera;
    [SerializeField] private CinemachineVirtualCamera PlayerCamera;
    [SerializeField] private float switchDelay = 2f;





    public void ActiveBallCamera(GameObject soccerBall)
    {
        BallCamera.Follow = soccerBall.transform;
        BallCamera.LookAt = soccerBall.transform;
        BallCamera.gameObject.SetActive(true);
        PlayerCamera.gameObject.SetActive(false);
    }   
    public void ActivePlayerCamera()
    {
        BallCamera.gameObject.SetActive(false);
        PlayerCamera.gameObject.SetActive(true);
    }
    public IEnumerator SwitchPlayerCamera()
    {
        yield return new WaitForSeconds(switchDelay);
        ActivePlayerCamera();
    }
}
