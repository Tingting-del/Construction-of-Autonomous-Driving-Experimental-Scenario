using UnityEngine;
using UnityEngine.InputSystem;

public class CustomRebindSaveLoad : MonoBehaviour
{
    public InputActionAsset actions;
    public string saveName;

    public void OnEnable()
    {
        if (!string.IsNullOrEmpty(saveName))
        {
            var rebinds = PlayerPrefs.GetString(saveName);
            if (!string.IsNullOrEmpty(rebinds))
                actions.LoadBindingOverridesFromJson(rebinds);
        }
    }

    public void OnDisable()
    {
        if (!string.IsNullOrEmpty(saveName))
        {
            var rebinds = actions.SaveBindingOverridesAsJson();
            PlayerPrefs.SetString(saveName, rebinds);
        }
    }
}
