using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIButton_Kick : MonoBehaviour
{
    [Header("Kick Button Settings")]
    [SerializeField] private Button kickButton;
    [SerializeField] private SoccerBall soccerBall;
    private void OnEnable()
    {
        kickButton.onClick.AddListener(OnKickButtonClicked);
    }
    private void OnDisable()
    {
        kickButton.onClick.RemoveListener(OnKickButtonClicked);
    }

    private void OnKickButtonClicked()
    {
        if (soccerBall != null)
        {
            soccerBall.Kick();
        }
    }

    public void SetSoccerBall(SoccerBall ball)
    {
        soccerBall = ball;
    }
    
    public void ActiveButton(bool enable)
    {
        gameObject.SetActive(enable);
    }
}
