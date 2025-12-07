using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class ActionValueDisplay : MonoBehaviour
{
    [SerializeField] private InputAction action;
    [SerializeField] private TMP_Text text;

    void Start()
    {
        action.performed += UpdateDisplay;
    }

    private void OnDestroy()
    {
        action.performed -= UpdateDisplay;
    }

    private void UpdateDisplay(InputAction.CallbackContext context)
    {
        text.text = $"{context.ReadValue<float>():F2}";
    }
}
