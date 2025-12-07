using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace UIFramework
{
    [CustomEditor(typeof(TableManager))]
    public class TableManagerEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            TableManager manager = target as TableManager;
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Add Row"))
            {
                manager.AddRow();
            }
            if (GUILayout.Button("Update Table"))
            {
                manager.UpdateTable();
            }
            GUILayout.EndHorizontal();
        }
    }
}
