using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : SingletonMonoBehaviour<UIManager>
{
    [Header("UI Buttons")]
    [SerializeField] private SerializableDictionary<ButtonType, UIButton> _uiBtns;

    [SerializeField] private Image fadeImage;
    [SerializeField] private float fadeDuration = 2f;


    private void Start()
    {
        FateBG(fadeDuration, 0f, false);
    }

    public void ShowButton(ButtonType buttonType, float duration, Action onComplete = null)
    {
        if (_uiBtns.TryGetValue(buttonType, out UIButton button))
        {
            button.ShowButton(duration, onComplete);
        }
        else
        {
            Debug.LogWarning($"UIController - No UIButton found for type: {buttonType}");
        }
    }

    public void HideButton(ButtonType buttonType, float duration)
    {
        if (_uiBtns.TryGetValue(buttonType, out UIButton button))
        {
            button.HideButton(duration);
        }
        else
        {
            Debug.LogWarning($"UIController - No UIButton found for type: {buttonType}");
        }
    }
    public void ClearOnClickAction(ButtonType buttonType)
    {
        if (_uiBtns.TryGetValue(buttonType, out UIButton button))
        {
            button.SetOnClickAction(null);
        }
        else
        {
            Debug.LogWarning($"UIController - No UIButton found for type: {buttonType}");
        }
    }
    public void FateBG(float duration, float targetAlpha, bool active, Action onComplete = null)
    {
        fadeImage.gameObject.SetActive(true);
        fadeImage.DOFade(targetAlpha, duration).OnComplete(() =>
        {
            fadeImage.gameObject.SetActive(active);
            onComplete?.Invoke();
            
        });
    }

}
