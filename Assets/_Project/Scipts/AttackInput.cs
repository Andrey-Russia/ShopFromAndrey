using UnityEngine;
using UnityEngine.InputSystem;
using KTs.Practice.Scripts;

public class AttackInput : MonoBehaviour
{
    [SerializeField] private Unit _unit;

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.hKey.wasPressedThisFrame)
        {
            _unit.TakeDamage(10);
        }

        if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
        {
            _unit.Attack();
        }
    }
}