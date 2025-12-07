using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class IndexUI : MonoBehaviour
{
    [SerializeField] CanvasGroup mainCG;
    [SerializeField] CanvasGroup settingsCG;
    public float animationDuration = 0.4f;
    float xOffset = 160f;

    void Start()
    {
        Time.timeScale = 1f;

        mainCG.alpha = 1;
        mainCG.interactable = true;
        mainCG.blocksRaycasts = true;
        mainCG.gameObject.SetActive(true);
        
        settingsCG.alpha = 0;
        settingsCG.interactable = false;
        settingsCG.blocksRaycasts = false;
        settingsCG.gameObject.SetActive(true);
        
        RectTransform settingsRT = settingsCG.transform as RectTransform;
        Vector2 p = settingsRT.anchoredPosition;
        p.x = xOffset;
        settingsRT.anchoredPosition = p;
    }

    public void SwitchPage(bool isSettingsPage)
    {
        RectTransform mainRT = mainCG.transform as RectTransform;
        RectTransform settingsRT = settingsCG.transform as RectTransform;

        if (isSettingsPage)
        {
            mainCG.DOFade(0, animationDuration);
            mainRT.DOAnchorPosX(-xOffset, animationDuration);
            settingsCG.DOFade(1, animationDuration);
            settingsRT.DOAnchorPosX(0, animationDuration);
        }
        else
        {
            mainCG.DOFade(1, animationDuration);
            mainRT.DOAnchorPosX(0, animationDuration);
            settingsCG.DOFade(0, animationDuration);
            settingsRT.DOAnchorPosX(xOffset, animationDuration);
        }

        mainCG.interactable = !isSettingsPage;
        mainCG.blocksRaycasts = !isSettingsPage;
        settingsCG.interactable = isSettingsPage;
        settingsCG.blocksRaycasts = isSettingsPage;
    }

    public void Exit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.ExitPlaymode();
#endif
        Application.Quit();
    }
}
