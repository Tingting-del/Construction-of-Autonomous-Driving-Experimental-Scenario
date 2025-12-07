using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace UIFramework
{
    public class TableManager : MonoBehaviour
    {
        [System.Serializable]
        public class ColumnSetting
        {
            public string headerName = "表头";
            public float width = 1;
            public CellType type;
            public GameObject cellPrefabOverride;
        }

        [SerializeField] RectTransform header;
        [SerializeField] GameObject headerCellPrefab;
        [SerializeField] RectTransform rowContainer;
        [SerializeField] GameObject rowPrefab;
        [SerializeField] GameObject cellPrefab;
        public List<ColumnSetting> columnSettings;
        public float fadeDuration;
        Dictionary<GameObject, Tweener> rowTweeners = new Dictionary<GameObject, Tweener>();

        void Start()
        {
            UpdateTable();
        }

        public void UpdateTable()
        {
            int columnCount = columnSettings.Count;
            if (columnCount < 1)
            {
                columnSettings.Add(new ColumnSetting());
                columnCount = 1;
            }
            if (header && headerCellPrefab)
            {
                int cellCount = header.childCount;
                int i;
                for (i = 0; i < cellCount && i < columnCount; i++)
                {
                    GameObject cellGO = header.GetChild(i).gameObject;
                    cellGO.GetComponent<LayoutElement>().flexibleWidth = columnSettings[i].width;
                    TableCell cell = cellGO.GetComponent<TableCell>();
                    cell.SetDisplay(columnSettings[i].type == CellType.Toggle ? CellType.Toggle : CellType.Text);
                    cell.Text = columnSettings[i].headerName;
                }
                for (i = cellCount; i < columnCount; i++)
                {
#if UNITY_EDITOR
                    GameObject cellGO = UnityEditor.PrefabUtility.InstantiatePrefab(headerCellPrefab) as GameObject;
                    cellGO.transform.SetParent(header);
                    cellGO.transform.localScale = headerCellPrefab.transform.localScale;
#else
                    GameObject cellGO = Instantiate(headerCellPrefab, header);
#endif
                    cellGO.GetComponent<LayoutElement>().flexibleWidth = columnSettings[i].width;
                    TableCell cell = cellGO.GetComponent<TableCell>();
                    cell.SetDisplay(columnSettings[i].type == CellType.Toggle ? CellType.Toggle : CellType.Text);
                    cell.Text = columnSettings[i].headerName;
                }
                for (i = columnCount; i < cellCount; i++)
                {
                    if (Application.isPlaying)
                        Destroy(header.GetChild(i).gameObject);
                    else
                        DestroyImmediate(header.GetChild(columnCount).gameObject);
                }
            }
            if (rowContainer && rowPrefab && cellPrefab)
            {
                int rowCount = rowContainer.childCount;
                for (int i = 0; i < rowCount; i++)
                {
                    SetupRow(rowContainer.GetChild(i));
                }
            }
        }

        void SetupRow(Transform row)
        {
            int columnCount = columnSettings.Count;
            int cellCount = row.childCount;
            int j;
            for (j = 0; j < cellCount && j < columnCount; j++)
            {
                GameObject cellGO = row.GetChild(j).gameObject;
                cellGO.GetComponent<LayoutElement>().flexibleWidth = columnSettings[j].width;
                TableCell cell = cellGO.GetComponent<TableCell>();
                cell.SetDisplay(columnSettings[j].type);
            }
            for (j = cellCount; j < columnCount; j++)
            {
                // GameObject cellGO = Instantiate(cellPrefab, row);
                GameObject prefab = columnSettings[j].type == CellType.Custom ? columnSettings[j].cellPrefabOverride : cellPrefab;
#if UNITY_EDITOR
                GameObject cellGO = UnityEditor.PrefabUtility.InstantiatePrefab(prefab) as GameObject;
                cellGO.transform.SetParent(row);
                cellGO.transform.localScale = prefab.transform.localScale;
#else
                GameObject cellGO = Instantiate(prefab, row);
#endif
                cellGO.GetComponent<LayoutElement>().flexibleWidth = columnSettings[j].width;
                {
                    TableCell cell = cellGO.GetComponent<TableCell>();
                    cell.SetDisplay(columnSettings[j].type);
                }
            }
            for (j = columnCount; j < cellCount; j++)
            {
                if (Application.isPlaying)
                    Destroy(row.GetChild(j).gameObject);
                else
                    DestroyImmediate(row.GetChild(columnCount).gameObject);
            }
        }

        /// <summary>
        /// 获取指定行的GameObject
        /// </summary>
        /// <param name="index">行索引</param>
        /// <returns></returns>
        public GameObject GetRow(int index)
        {
            if (index < 0 || index >= rowContainer.childCount) return null;
            return rowContainer?.GetChild(index).gameObject;
        }

        /// <summary>
        /// 获取指定行与指定列的GameObject
        /// </summary>
        /// <param name="row">行索引</param>
        /// <param name="column">列索引</param>
        /// <returns></returns>
        public TableCell GetCell(int row, int column)
        {
            if (row < 0 || row >= rowContainer.childCount) return null;
            return rowContainer?.GetChild(row).GetChild(column)?.GetComponent<TableCell>();
        }

        public T GetCell<T>(int row, int column) where T : Component
        {
            if (row < 0 || row >= rowContainer.childCount) return null;
            return rowContainer?.GetChild(row).GetChild(column)?.GetComponent<T>();
        }

        public GameObject GetCellGO(int row, int column)
        {
            if (row < 0 || row >= rowContainer.childCount) return null;
            return rowContainer?.GetChild(row).GetChild(column)?.gameObject;
        }

        /// <summary>
        /// 添加一行
        /// </summary>
        /// <param name="index">插入位置</param>
        /// <returns>所添加的行</returns>
        public GameObject AddRow(int index)
        {
#if UNITY_EDITOR
            GameObject newRow = UnityEditor.PrefabUtility.InstantiatePrefab(rowPrefab) as GameObject;
            newRow.transform.SetParent(rowContainer);
            newRow.transform.localScale = rowPrefab.transform.localScale;
#else
            GameObject newRow = Instantiate(rowPrefab, rowContainer);
#endif
            newRow.transform.SetSiblingIndex(index);
            if (Application.isPlaying)
                ShowRow(newRow, true);
            SetupRow(newRow.transform);
            return newRow;
        }

        /// <summary>
        /// 添加一行至最后
        /// </summary>
        /// <returns>所添加的行</returns>
        public GameObject AddRow()
        {
            return AddRow(rowContainer.childCount);
        }

        /// <summary>
        /// 删除一行
        /// </summary>
        /// <param name="index">行索引</param>
        /// <returns>删除中动画</returns>
        public Tweener DeleteRow(int index)
        {
            if (index < 0 || index >= rowContainer.childCount) return null;
            var row = rowContainer?.GetChild(index).gameObject;
            // GameObject row = HideRow(index);
            return DeleteRow(row);
        }

        public Tweener DeleteRow(GameObject row)
        {
            if (row.transform.parent == rowContainer)
            {
                HideRow(row);
                rowTweeners[row].onComplete += () =>
                {
                    rowTweeners.Remove(row);
                    Destroy(row);
                };
                return rowTweeners[row];
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// 立即删除一行
        /// </summary>
        /// <param name="index">行索引</param>
        public void DeleteRowImmediately(int index)
        {
            if (index < 0 || index >= rowContainer.childCount) return;
            var row = rowContainer?.GetChild(index).gameObject;
            if (row)
            {
                if (rowTweeners.ContainsKey(row)) rowTweeners.Remove(row);
                Destroy(rowContainer?.GetChild(index).gameObject);
            }
        }

        public void ClearRow(bool isAnimated)
        {
            int rowCount = rowContainer.childCount;
            if (isAnimated)
            {
                for (int i = 0; i < rowCount; i++)
                {
                    DeleteRow(i);
                }
            }
            else
            {
                for (int i = 0; i < rowCount; i++)
                {
                    DeleteRowImmediately(i);
                }
            }
        }

        /// <summary>
        /// 隐藏一行
        /// </summary>
        /// <param name="index">行索引</param>
        /// <param name="initAlpha">是否初始化该行透明度为1</param>
        /// <returns></returns>
        public void HideRow(int index, bool initAlpha = false)
        {
            if (index < 0 || index >= rowContainer.childCount) return;
            var row = rowContainer?.GetChild(index).gameObject;
            HideRow(row, initAlpha);
        }

        public void HideRow(GameObject row, bool initAlpha = false)
        {
            if (row.transform.parent == rowContainer)
            {
                var le = GetOrAddComponent<LayoutElement>(row);
                le.ignoreLayout = true;
                var cg = GetOrAddComponent<CanvasGroup>(row);
                if (initAlpha) cg.alpha = 1;
                if (rowTweeners.ContainsKey(row)) rowTweeners[row].Kill();
                rowTweeners[row] = cg.DOFade(0, fadeDuration).SetEase(Ease.Linear).OnComplete(() => row.SetActive(false));
            }
        }

        /// <summary>
        /// 显示一行
        /// </summary>
        /// <param name="index">行索引</param>
        /// <param name="initAlpha">是否初始化该行透明度为0</param>
        /// <returns></returns>
        public void ShowRow(int index, bool initAlpha = false)
        {
            if (index < 0 || index >= rowContainer.childCount) return;
            var row = rowContainer?.GetChild(index).gameObject;
            ShowRow(row, initAlpha);
        }

        public void ShowRow(GameObject row, bool initAlpha = false)
        {
            if (row.transform.parent == rowContainer)
            {
                row.SetActive(true);
                var le = GetOrAddComponent<LayoutElement>(row);
                le.ignoreLayout = false;
                var cg = GetOrAddComponent<CanvasGroup>(row);
                if (initAlpha) cg.alpha = 0;
                if (rowTweeners.ContainsKey(row)) rowTweeners[row].Kill();
                rowTweeners[row] = cg.DOFade(1, fadeDuration).SetEase(Ease.Linear);
            }
        }

        static T GetOrAddComponent<T>(GameObject go) where T : Component
        {
            T c = go.GetComponent<T>();
            if (!c)
            {
                c = go.AddComponent<T>();
            }
            return c;
        }

        public void SelectRow(bool isSelected, GameObject row)
        {
            if (row.transform.parent == rowContainer)
            {
                Image image = row.GetComponent<Image>();
                if (image)
                {
                    image.DOFade(isSelected ? 0.1f : 0f, fadeDuration);
                }
            }
        }

#if UNITY_EDITOR
        void OnValidate()
        {
            UnityEditor.EditorApplication.delayCall += Validate;
        }

        void Validate()
        {
            UnityEditor.EditorApplication.delayCall -= Validate;
            if (this == null) return;
            // 检查是否为保存为文件的预制体
            if (!UnityEditor.EditorUtility.IsPersistent(gameObject) && !UnityEditor.SceneManagement.EditorSceneManager.IsPreviewSceneObject(gameObject))
                UpdateTable();
        }
#endif
    }
}
