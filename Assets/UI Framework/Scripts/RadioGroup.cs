using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using DG.Tweening;
using TMPro;

namespace UIFramework
{
    public class RadioGroup : MonoBehaviour
    {
        [SerializeField] RectTransform isOnIndicator;
        public TMP_FontAsset offTextAsset;
        public TMP_FontAsset onTextAsset;
        public float transitionDuration = 0.4f;
        ToggleGroup tg;
        public UnityAction action;

        void Start()
        {
            tg = GetComponent<ToggleGroup>();
            isOnIndicator.gameObject.SetActive(true);
            Toggle[] toggles = GetComponentsInChildren<Toggle>();

            foreach (Toggle toggle in toggles)
            {
                if (toggle.group == null) toggle.group = tg;
                if (toggle.group == tg)
                {
                    RectTransform toggleRT = toggle.transform as RectTransform;
                    toggle.onValueChanged.AddListener(x =>
                    {
                        if (x)
                        {
                            // isOnIndicator.anchoredPosition = new Vector2(toggleRT.anchoredPosition.x, isOnIndicator.anchoredPosition.y);
                            isOnIndicator.DOAnchorPosX(toggleRT.offsetMin.x, transitionDuration);
                            DOTween.To(() => isOnIndicator.sizeDelta.x, x => isOnIndicator.sizeDelta = new Vector2(x, isOnIndicator.sizeDelta.y), toggleRT.rect.width, transitionDuration);
                            toggle.GetComponentInChildren<TMP_Text>().font = onTextAsset;
                        }
                        else
                        {
                            toggle.GetComponentInChildren<TMP_Text>().font = offTextAsset;
                        }
                    });
                }
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(transform as RectTransform);
            RectTransform currentRT = tg.GetFirstActiveToggle().transform as RectTransform;
            isOnIndicator.anchoredPosition = new Vector2(currentRT.offsetMin.x, isOnIndicator.anchoredPosition.y);
            isOnIndicator.sizeDelta = new Vector2(currentRT.rect.width, isOnIndicator.sizeDelta.y);
            currentRT.GetComponentInChildren<TMP_Text>().font = onTextAsset;
        }
    }
}
