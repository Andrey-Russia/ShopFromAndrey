using UnityEngine;
using UnityEngine.InputSystem;

public class PanelToggle : MonoBehaviour
{
    [Header("Panel_setting")]
    [SerializeField] private GameObject _panel;

    public void Open()
    {
        if (_panel != null)
            _panel.SetActive(true);
    }
    public void Close()
    {
        if (_panel != null)
            _panel.SetActive(false);
    }

    public void TogglePanel(InputAction.CallbackContext context)
    {
        if (context.performed)
            Open();
    }
    public void ClosePanel(InputAction.CallbackContext context)
    {
        if (context.performed)
            Close();
    }
}