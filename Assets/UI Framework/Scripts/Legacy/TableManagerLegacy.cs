using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class TableManagerLegacy : MonoBehaviour
{
    public GameObject rowPrefab;
    public Transform rowParent;
    public float animationDuration;
    const string rowTransitionName = "Row Transition";

    // 测试
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            DeleteRow(0, true);
            // Debug.Log(GetRow(9));
        }
    }

    /// <summary>
    /// 使用递归生成物体列表
    /// </summary>
    /// <param name="list"></param>
    /// <param name="parent"></param>
    void GetRowList(List<GameObject> list, Transform parent)
    {
        for (int i = 0; i < parent.childCount; i++)
        {
            Transform child = parent.GetChild(i);
            if (child.gameObject.name == rowTransitionName)
            {
                GetRowList(list, child);
            }
            else
            {
                list.Add(child.gameObject);
            }
        }
    }

    /// <summary>
    /// 使用递归搜索非动画过渡的子物体
    /// </summary>
    /// <param name="index">目标索引</param>
    /// <param name="parent">当前搜索父物体</param>
    /// <param name="count">当前索引</param>
    /// <returns></returns>
    GameObject GetRow(int index, Transform parent, ref int count)
    {
        for (int i = 0; i < parent.childCount; i++)
        {
            Transform child = parent.GetChild(i);
            if (child.gameObject.name == rowTransitionName)
            {
                GameObject row = GetRow(index, child, ref count);
                if (row) return row;
            }
            else if (count == index)
            {
                return child.gameObject;
            }
            else
            {
                count++;
            }
        }
        return null;
    }

    // 公开封装
    public GameObject GetRow(int index)
    {
        if (index < 0) return null;
        int count = 0;
        return GetRow(index, rowParent, ref count);
    }

    public GameObject GetCell(int row, int column)
    {
        List<GameObject> rowList = new List<GameObject>();
        GetRowList(rowList, rowParent);
        if (row < rowList.Count && row >= 0)
        {
            Transform rowT = rowList[row].transform;
            if (column < rowT.childCount && column >= 0)
            {
                return rowT.GetChild(column).gameObject;
            }
        }
        return null;
    }

    public void DeleteRow(int position, bool animated)
    {
        // List<GameObject> rowList = new List<GameObject>();
        // GetRowList(rowList, rowParent);
        // if (position < 0 || position >= rowList.Count) return;
        // GameObject targetRow = rowList[position];

        GameObject targetRow = GetRow(position);
        if (!targetRow) return;

        if (animated)
        {
            int rowHeight = (int)((targetRow.transform as RectTransform).sizeDelta.y);
            CanvasGroup targetRowCG = targetRow.GetComponent<CanvasGroup>();
            if (!targetRowCG) targetRowCG = targetRow.AddComponent<CanvasGroup>();
            targetRowCG.DOFade(0, animationDuration).OnComplete(() => Destroy(targetRow));

            Transform parent = targetRow.transform.parent;
            int childNum = parent.childCount;
            if (position < childNum - 1)
            {
                GameObject rowBehind = new GameObject(rowTransitionName);
                var rect = rowBehind.AddComponent<RectTransform>();
                var layoutGroup = rowBehind.AddComponent<VerticalLayoutGroup>();
                layoutGroup.childControlHeight = false;
                layoutGroup.childAlignment = TextAnchor.UpperCenter;
                rowBehind.transform.SetParent(parent);
                rowBehind.transform.localScale = Vector3.one;
                for (int i = position + 1; i < childNum; i++)
                {
                    var childRect = parent.GetChild(position + 1) as RectTransform;
                    if (childRect.position.y + childRect.sizeDelta.y / 2 < 0) break;
                    childRect.SetParent(rowBehind.transform);
                }
                rowBehind.transform.SetSiblingIndex(position + 1);
                LayoutRebuilder.ForceRebuildLayoutImmediate(rowBehind.transform as RectTransform);
                rect.sizeDelta = new Vector2(rect.sizeDelta.x, layoutGroup.preferredHeight);

                DOTween.To(() => layoutGroup.padding.bottom,
                x =>
                {
                    layoutGroup.padding.bottom = x;
                    layoutGroup.padding.top = -x;
                    layoutGroup.CalculateLayoutInputVertical();
                    layoutGroup.SetLayoutVertical();
                },
                rowHeight, animationDuration)
                .OnComplete(() =>
                {
                    int childCount = rowBehind.transform.childCount;
                    for (int i = 0; i < childCount; i++)
                    {
                        Transform child = rowBehind.transform.GetChild(0);
                        child.SetParent(rowBehind.transform.parent);
                        child.SetSiblingIndex(rowBehind.transform.GetSiblingIndex() + 1);
                    }
                    Destroy(rowBehind);
                });
            }
        }
        else
        {
            Destroy(targetRow);
        }
    }

    /// <summary>
    /// 默认添加到最后一行
    /// </summary>
    /// <param name="animated">是否使用动画过渡</param>
    public void InsertRow(bool animated)
    {
        if (rowPrefab)
        {
            GameObject newRow = Instantiate(rowPrefab, rowParent);
            InsertRow(newRow, rowParent.childCount, animated);
        }
    }

    public void InsertRow(int position, bool animated)
    {
        if (rowPrefab)
        {
            GameObject newRow = Instantiate(rowPrefab, rowParent);
            InsertRow(newRow, position, animated);
        }
    }

    public void InsertRow(GameObject newRow, int position, bool animated)
    {
        // GameObject newRow = Instantiate(rowPrefab, rowParent);
        newRow.transform.SetSiblingIndex(position);

        // 过渡动画
        if (animated)
        {
            int rowHeight = (int)((newRow.transform as RectTransform).sizeDelta.y);
            // LayoutRebuilder.ForceRebuildLayoutImmediate(rowParent as RectTransform);
            CanvasGroup newRowCG = newRow.GetComponent<CanvasGroup>();
            if (!newRowCG) newRowCG = newRow.AddComponent<CanvasGroup>();
            newRowCG.alpha = 0;
            newRowCG.DOFade(1, animationDuration).OnComplete(() => Destroy(newRowCG));

            int rowNum = rowParent.childCount;
            if (position < rowNum - 1)
            {
                // 连续添加时动画存在不连贯问题
                // for (int i = position + 1; i < rowNum; i++)
                // {
                //     HorizontalLayoutGroup hlg = rowParent.GetChild(i).GetComponent<HorizontalLayoutGroup>();
                //     if (hlg)
                //     {
                //         hlg.padding.bottom = newHeight;
                //         hlg.padding.top = -newHeight;
                //         DOTween.To(() => hlg.padding.bottom, x => { hlg.padding.bottom = x; hlg.padding.top = -x; LayoutRebuilder.MarkLayoutForRebuild(rowParent as RectTransform); }, 0, animationDuration);
                //     }
                // }

                // 将后续列移动到一个新物体中，添加自动布局，对该物体做padding偏移动画
                GameObject rowBehind = new GameObject("Row Transition");
                var rect = rowBehind.AddComponent<RectTransform>();
                var layoutGroup = rowBehind.AddComponent<VerticalLayoutGroup>();
                layoutGroup.childControlHeight = false;
                layoutGroup.childAlignment = TextAnchor.UpperCenter;
                rowBehind.transform.SetParent(rowParent);
                rowBehind.transform.localScale = Vector3.one;
                for (int i = position + 1; i < rowNum; i++)
                {
                    var childRect = rowParent.GetChild(position + 1) as RectTransform;
                    if (childRect.position.y + childRect.sizeDelta.y / 2 < 0) break;
                    childRect.SetParent(rowBehind.transform);
                }
                rowBehind.transform.SetSiblingIndex(position + 1);
                LayoutRebuilder.ForceRebuildLayoutImmediate(rowBehind.transform as RectTransform);
                rect.sizeDelta = new Vector2(rect.sizeDelta.x, layoutGroup.preferredHeight);

                layoutGroup.padding.bottom = rowHeight;
                layoutGroup.padding.top = -rowHeight;
                DOTween.To(() => layoutGroup.padding.bottom,
                x =>
                {
                    layoutGroup.padding.bottom = x;
                    layoutGroup.padding.top = -x;
                    // (Fixed) TODO: 自动布局物体太多时，LayoutRebuilder.MarkLayoutForRebuild性能开销较大，考虑优化
                    // LayoutRebuilder.MarkLayoutForRebuild(rowBehind.transform.GetChild(0) as RectTransform);
                    layoutGroup.CalculateLayoutInputVertical();
                    layoutGroup.SetLayoutVertical();
                },
                0, animationDuration)
                .OnComplete(() =>
                {
                    int childCount = rowBehind.transform.childCount;
                    for (int i = 0; i < childCount; i++)
                    {
                        rowBehind.transform.GetChild(0).SetParent(rowBehind.transform.parent);
                    }
                    Destroy(rowBehind);
                });
            }
        }
    }
}
