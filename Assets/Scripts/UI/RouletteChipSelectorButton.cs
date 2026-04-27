using System;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class RouletteChipSelectorButton : MonoBehaviour
{
    [Header("Bindings")]
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text valueText;
    [SerializeField] private CanvasGroup selectedHighlight;

    [Header("Chip")]
    [SerializeField] [Min(0)] private int chipValue;

    public int ChipValue => chipValue;

    public event Action<int> ChipSelected;

    public void SetChipValue(int value)
    {
        chipValue = Mathf.Max(0, value);
        valueText.text = RouletteFormatUtility.FormatChips(chipValue);
    }

    public void SetSelected(bool selected)
    {
        selectedHighlight.alpha = selected ? 1f : 0f;
    }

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
        ChipSelected?.Invoke(chipValue);
    }
}
