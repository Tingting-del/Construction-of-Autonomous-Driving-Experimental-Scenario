using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace UIFramework
{
    public enum CellType
    {
        Text,
        Image,
        Toggle,
        Custom,
    }

    public class TableCell : MonoBehaviour
    {
        [SerializeField] TMP_Text text;
        [SerializeField] Image image;
        [SerializeField] Toggle toggle;

        public string Text
        {
            get => text.text;
            set => text.text = value;
        }

        public Sprite Image
        {
            get => image.sprite;
            set => image.sprite = value;
        }

        public bool Toggle
        {
            get => toggle.isOn;
            set => toggle.isOn = value;
        }

        public virtual void SetDisplay(CellType type)
        {
            text.gameObject.SetActive(false);
            image.gameObject.SetActive(false);
            toggle.gameObject.SetActive(false);
            switch (type)
            {
                case CellType.Text:
                    text.gameObject.SetActive(true);
                    break;
                case CellType.Image:
                    image.gameObject.SetActive(true);
                    break;
                case CellType.Toggle:
                    toggle.gameObject.SetActive(true);
                    break;
                default:
                    break;
            }
        }
    }
}
