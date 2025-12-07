using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UIFramework
{
    public class ScrollPagination : MonoBehaviour
    {
        [SerializeField] RectTransform content;
        [SerializeField] GameObject pagerPrefab;

        void Awake()
        {
            UpdatePagers();
        }

        public void UpdatePagers()
        {
            if (content && pagerPrefab)
            {
                int diff = content.childCount - transform.childCount;
                // 缺少pager
                for (int i = 0; i < diff; i++)
                {
                    Instantiate(pagerPrefab, transform);
                }
                // 多余pager
                for (int i = 0; i > diff; i--)
                {
                    DestroyImmediate(transform.GetChild(0).gameObject);
                }
            }
        }
    }
}
