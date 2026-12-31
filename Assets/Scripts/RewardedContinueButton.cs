using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Adds a "Continue (watch ad)" button to a game over panel at runtime, so no
/// scene has to be edited. It copies the panel's existing button that calls
/// the given method (for example "Restart"), places the copy just above it and
/// only shows it while a rewarded ad is ready.
/// </summary>
public static class RewardedContinueButton
{
    const string Label = "Continue (Watch Ad)";
    static readonly Dictionary<GameObject, Button> created = new Dictionary<GameObject, Button>();

    public static void Offer(GameObject panel, string templateMethod, Action onReward)
    {
        if (panel == null) return;

        Button button = GetOrCreate(panel, templateMethod);
        if (button == null) return;

        button.gameObject.SetActive(AdsManager.IsRewardedReady);
        button.interactable = true;
        button.onClick = new Button.ButtonClickedEvent();
        button.onClick.AddListener(() =>
        {
            button.interactable = false;
            AdsManager.ShowRewarded(
                onReward: () =>
                {
                    button.gameObject.SetActive(false);
                    onReward?.Invoke();
                },
                onUnavailable: () => button.gameObject.SetActive(false));
        });
    }

    static Button GetOrCreate(GameObject panel, string templateMethod)
    {
        // Keyed by the panel itself (GetInstanceID is an error in newer Unity versions).
        GameObject key = panel;
        if (created.TryGetValue(key, out Button existing) && existing != null) return existing;

        Button template = FindTemplate(panel, templateMethod);
        if (template == null)
        {
            Debug.LogWarning("[AdsManager] No '" + templateMethod + "' button found on " + panel.name);
            return null;
        }

        GameObject copy = UnityEngine.Object.Instantiate(template.gameObject, template.transform.parent);
        copy.name = "RewardedContinueButton";

        var rect = copy.GetComponent<RectTransform>();
        var templateRect = template.GetComponent<RectTransform>();
        if (rect != null && templateRect != null)
            rect.anchoredPosition = templateRect.anchoredPosition +
                                    new Vector2(0f, templateRect.rect.height * 1.25f);

        var tmp = copy.GetComponentInChildren<TMPro.TMP_Text>(true);
        if (tmp != null) tmp.text = Label;
        var legacy = copy.GetComponentInChildren<Text>(true);
        if (legacy != null) legacy.text = Label;

        var button = copy.GetComponent<Button>();
        // Drop the copied persistent onClick (it would call the template's method).
        button.onClick = new Button.ButtonClickedEvent();
        created[key] = button;
        return button;
    }

    static Button FindTemplate(GameObject panel, string method)
    {
        foreach (var b in panel.GetComponentsInChildren<Button>(true))
        {
            for (int i = 0; i < b.onClick.GetPersistentEventCount(); i++)
                if (b.onClick.GetPersistentMethodName(i) == method)
                    return b;
        }
        return null;
    }
}
