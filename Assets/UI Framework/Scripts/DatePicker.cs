using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using DG.Tweening;
using TMPro;

namespace UIFramework
{
    public class DatePicker : Selectable, IPointerClickHandler, ISubmitHandler, ICancelHandler
    {
        public bool isUnselected = true;
        public DateTime date;
        public bool isEndOfDay;
        private DateTime procDate;
        [SerializeField] RectTransform calendar;
        private bool isValidCalendar = false;
        [SerializeField] RectTransform dayPicker;
        private List<Button> dayPickerButtons;
        private List<TMP_Text> dayPickerTexts;
        [SerializeField] TMP_Text label;
        [SerializeField] TMP_InputField yearText;
        [SerializeField] TMP_Text monthText;
        private CanvasGroup calendarCG;
        private GameObject blocker;
        public float fadeDuration = 0.1f;
        private Tweener tweener;
        public UnityEvent<DateTime, bool> onValueChanged;

        public void OnCancel(BaseEventData eventData)
        {
            Hide();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            Show();
        }

        public void OnSubmit(BaseEventData eventData)
        {
            Show();
        }

        protected override void OnDisable()
        {
            if (blocker)
            {
                Destroy(blocker);
                blocker = null;
            }
        }

        protected override void Start()
        {
            date = procDate = DateTime.Today;
            label.text = "不限";

            calendarCG = GetOrAddComponent<CanvasGroup>(calendar.gameObject);
            yearText.onEndEdit.AddListener(x =>
            {
                int year = int.Parse(x);
                if (year < 1)
                {
                    year = 1;
                    yearText.text = year.ToString();
                }
                procDate = new DateTime(year, procDate.Month, procDate.Day);
                UpdateCalendar();
            });
            dayPickerButtons = new List<Button>();
            dayPicker.GetComponentsInChildren(true, dayPickerButtons);
            dayPickerTexts = new List<TMP_Text>();
            int count = dayPickerButtons.Count;
            for (int i = 0; i < count - 1; i++)
            {
                var btnText = dayPickerButtons[i].GetComponentInChildren<TMP_Text>();
                dayPickerButtons[i].onClick.AddListener(() =>
                {
                    isUnselected = false;
                    date = new DateTime(procDate.Year, procDate.Month, int.Parse(btnText.text));
                    if (isEndOfDay)
                    {
                        date = date.AddDays(1).AddMilliseconds(-1);
                    }
                    Hide();
                    onValueChanged.Invoke(date, isUnselected);
                });
                dayPickerTexts.Add(btnText);
            }
            dayPickerButtons[^1].onClick.AddListener(() =>
            {
                isUnselected = true;
                Hide();
                onValueChanged.Invoke(date, isUnselected);
            });

            UpdateCalendar();

            calendar.gameObject.SetActive(false);
            calendarCG.alpha = 0;
        }

        static T GetOrAddComponent<T>(GameObject go) where T : Component
        {
            T comp = go.GetComponent<T>();
            if (!comp)
                comp = go.AddComponent<T>();
            return comp;
        }

        void SetupCalendar()
        {
            Canvas popupCanvas = GetOrAddComponent<Canvas>(calendar.gameObject);
            GetOrAddComponent<GraphicRaycaster>(calendar.gameObject);
            popupCanvas.overrideSorting = true;
            popupCanvas.sortingOrder = 30000;
            isValidCalendar = true;
        }

        /// <summary>
        /// Create a blocker that blocks clicks to other controls while the dropdown list is open.
        /// </summary>
        /// <remarks>
        /// Override this method to implement a different way to obtain a blocker GameObject.
        /// </remarks>
        /// <param name="rootCanvas">The root canvas the dropdown is under.</param>
        /// <returns>The created blocker object</returns>
        protected virtual GameObject CreateBlocker(Canvas rootCanvas)
        {
            // Create blocker GameObject.
            GameObject newBlocker = new("Blocker");

            // Setup blocker RectTransform to cover entire root canvas area.
            RectTransform blockerRect = newBlocker.AddComponent<RectTransform>();
            blockerRect.SetParent(rootCanvas.transform, false);
            blockerRect.anchorMin = Vector3.zero;
            blockerRect.anchorMax = Vector3.one;
            blockerRect.sizeDelta = Vector2.zero;

            // Make blocker be in separate canvas in same layer as dropdown and in layer just below it.
            Canvas blockerCanvas = newBlocker.AddComponent<Canvas>();
            blockerCanvas.overrideSorting = true;
            Canvas popupCanvas = GetOrAddComponent<Canvas>(calendar.gameObject);
            popupCanvas.overrideSorting = true;
            popupCanvas.sortingOrder = 30000;
            blockerCanvas.sortingLayerID = popupCanvas.sortingLayerID;
            blockerCanvas.sortingOrder = popupCanvas.sortingOrder - 1;

            // Find the Canvas that this dropdown is a part of
            Canvas parentCanvas = null;
            Transform parentTransform = transform.parent;
            while (parentTransform != null)
            {
                parentCanvas = parentTransform.GetComponent<Canvas>();
                if (parentCanvas != null)
                    break;

                parentTransform = parentTransform.parent;
            }

            // If we have a parent canvas, apply the same raycasters as the parent for consistency.
            if (parentCanvas != null)
            {
                Component[] components = parentCanvas.GetComponents<BaseRaycaster>();
                for (int i = 0; i < components.Length; i++)
                {
                    Type raycasterType = components[i].GetType();
                    if (newBlocker.GetComponent(raycasterType) == null)
                    {
                        newBlocker.AddComponent(raycasterType);
                    }
                }
            }
            else
            {
                // Add raycaster since it's needed to block.
                GetOrAddComponent<GraphicRaycaster>(newBlocker);
            }


            // Add image since it's needed to block, but make it clear.
            Image blockerImage = newBlocker.AddComponent<Image>();
            blockerImage.color = Color.clear;

            // Add button since it's needed to block, and to close the dropdown when blocking area is clicked.
            Button blockerButton = newBlocker.AddComponent<Button>();
            blockerButton.onClick.AddListener(Hide);

            return newBlocker;
        }

        /// <summary>
        /// 隐藏日历
        /// </summary>
        public void Hide()
        {
            label.text = isUnselected ? "不限" : $"{date.Year:D4}-{date.Month:D2}-{date.Day:D2}";
            if (calendar)
            {
                calendar.gameObject.SetActive(true);
                if (tweener != null && tweener.active) tweener.Kill();
                tweener = calendarCG.DOFade(0, fadeDuration).OnComplete(() => calendar.gameObject.SetActive(false));
            }
            if (blocker)
            {
                Destroy(blocker);
                blocker = null;
            }
        }

        /// <summary>
        /// 显示日历
        /// </summary>
        public void Show()
        {
            if (calendar.gameObject.activeSelf) return;

            if (!isValidCalendar) SetupCalendar();
            List<Canvas> list = new();
            gameObject.GetComponentsInParent(false, list);
            Canvas rootCanvas = list[^1];
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].isRootCanvas)
                {
                    rootCanvas = list[i];
                    break;
                }
            }
            calendar.GetComponent<Canvas>().sortingLayerID = rootCanvas.sortingLayerID;

            procDate = date;
            UpdateCalendar();
            if (calendar)
            {
                calendar.gameObject.SetActive(true);
                if (tweener != null && tweener.active) tweener.Kill();
                tweener = calendarCG.DOFade(1, fadeDuration);
            }


            blocker = CreateBlocker(rootCanvas);
        }

        public void UpdateCalendar()
        {
            int year = procDate.Year, month = procDate.Month;
            int dayNum = DateTime.DaysInMonth(year, month);
            int firstDayOfWeek = (int)new DateTime(year, month, 1).DayOfWeek;
            int buttonNum = dayPickerButtons.Count;
            int i, j;
            bool isSameMonth = year == date.Year && month == date.Month;
            for (i = 0; i < firstDayOfWeek; i++)
            {
                dayPickerButtons[i].interactable = false;
                dayPickerTexts[i].text = null;
            }
            for (i = firstDayOfWeek, j = 1; i < firstDayOfWeek + dayNum; i++, j++)
            {
                dayPickerButtons[i].interactable = true;
                dayPickerTexts[i].text = j.ToString();
                if (isSameMonth && j == date.Day)
                {
                    dayPickerButtons[i].Select();
                }
            }
            for (i = firstDayOfWeek + dayNum; i < buttonNum - 1; i++)
            {
                dayPickerButtons[i].interactable = false;
                dayPickerTexts[i].text = null;
            }
            yearText.text = procDate.Year.ToString();
            monthText.text = procDate.Month.ToString() + "月";
        }

        public void ChangeYear(int delta)
        {
            procDate = procDate.AddYears(delta);
            UpdateCalendar();
        }

        public void ChangeMonth(int delta)
        {
            procDate = procDate.AddMonths(delta);
            UpdateCalendar();
        }
    }
}
