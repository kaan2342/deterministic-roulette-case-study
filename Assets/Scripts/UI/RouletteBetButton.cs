using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class RouletteBetButton : MonoBehaviour
{
    [Header("Bindings")]
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text labelText;

    [Header("Bet")]
    [SerializeField] private string betId;

    public event Action<string> BetRequested;

    public void SetInteractable(bool interactable)
    {
        button.interactable = interactable;
    }
    
    private void OnEnable()
    {
        button.onClick.AddListener(HandleClicked);
    }

    private void OnDisable()
    {
        button.onClick.RemoveListener(HandleClicked);
    }

    private void HandleClicked()
    {
        BetRequested?.Invoke(betId);
    }
}
