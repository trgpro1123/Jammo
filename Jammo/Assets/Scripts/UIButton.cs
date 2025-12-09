using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class UIButton : MonoBehaviour
{

    [Header("Button Settings")]
    [SerializeField] private ButtonType _buttonType; public ButtonType ButtonType => _buttonType;
    [SerializeField] private Transform _button;

    private bool _isShow;
    private Tween _tween;
    private Action actionOnClick;

    private void OnEnable()
    {
        _button.GetComponent<Button>().onClick.AddListener(OnKickButtonClicked);
    }
    private void OnDisable()
    {
        _button.GetComponent<Button>().onClick.RemoveListener(OnKickButtonClicked);
    }


    public void ShowButton(float duration, Action onComplete = null)
    {
        if (_isShow) return;
        _isShow = true;

        _tween?.Kill();

        _button.gameObject.SetActive(true);
        _button.transform.localScale = Vector3.zero;
        _tween = _button.transform.DOScale(1f, duration);
        if (onComplete != null)
            _tween.OnComplete(() => actionOnClick = onComplete);
    }

    public void HideButton(float duration)
    {
        _isShow = false;
        _tween?.Kill();

        _tween = _button.transform.DOScale(0f, duration).OnComplete(() =>
        {
            _button.gameObject.SetActive(false);
        });
    }

    private void OnKickButtonClicked()
    {
        actionOnClick?.Invoke();
    }
    public void SetOnClickAction(Action onClickAction)
    {
        actionOnClick = onClickAction;
    }
    
}
