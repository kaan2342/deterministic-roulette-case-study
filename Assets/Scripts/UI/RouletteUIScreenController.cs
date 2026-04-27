using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class RouletteUIScreenController : MonoBehaviour
{
    [Header("Betting UI Groups")]
    [SerializeField] private UISlideFadeGroup[] bettingSlideGroups;

    [Header("Result Reveal")]
    [SerializeField] private RouletteResultRevealView resultRevealView;

    private void Awake()
    {
        SetBettingUIInstantVisible();
        HideResultReveal();
    }

    public IEnumerator ShowBettingUIRoutine()
    {
        SetBettingInteractable(false);

        var maxDuration = 0f;
        for (var index = 0; index < bettingSlideGroups.Length; index++)
        {
            var group = bettingSlideGroups[index];
            if (group == null)
            {
                continue;
            }

            group.Show();
            if (group.Duration > maxDuration)
            {
                maxDuration = group.Duration;
            }
        }

        if (maxDuration > 0f)
        {
            yield return new WaitForSeconds(maxDuration);
        }

        SetBettingInteractable(true);
    }

    public IEnumerator HideBettingUIRoutine()
    {
        SetBettingInteractable(false);

        var maxDuration = 0f;
        for (var index = 0; index < bettingSlideGroups.Length; index++)
        {
            var group = bettingSlideGroups[index];
            if (group == null)
            {
                continue;
            }

            group.Hide();
            if (group.Duration > maxDuration)
            {
                maxDuration = group.Duration;
            }
        }

        if (maxDuration > 0f)
        {
            yield return new WaitForSeconds(maxDuration);
        }
    }

    public void SetBettingInteractable(bool value)
    {
        for (var index = 0; index < bettingSlideGroups.Length; index++)
        {
            var group = bettingSlideGroups[index];
            if (group != null)
            {
                group.SetInteractable(value);
            }
        }
    }

    public IEnumerator ShowResultRevealRoutine(RouletteNumber number, RouletteColor color)
    {
        if (resultRevealView != null)
        {
            yield return resultRevealView.ShowRoutine(number, color);
        }
    }

    public void HideResultReveal()
    {
        if (resultRevealView != null)
        {
            resultRevealView.SetInstantHidden();
        }
    }

    public IEnumerator HideResultRevealRoutine()
    {
        if (resultRevealView != null)
        {
            yield return resultRevealView.HideRoutine();
        }
    }

    public void SetBettingUIInstantVisible()
    {
        for (var index = 0; index < bettingSlideGroups.Length; index++)
        {
            bettingSlideGroups[index]?.SetInstantVisible();
        }

        SetBettingInteractable(true);
    }
}
