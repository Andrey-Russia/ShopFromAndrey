using UnityEngine;
using UnityEngine.UI;
using TMPro;
using KTs.Practice.Scripts;

public class UnitHealthView : MonoBehaviour
{
    [SerializeField] private Unit _unit;
    [SerializeField] private Image _fill;
    [SerializeField] private TMP_Text _text;

    private int _maxHealth;

    private void Start()
    {
        _maxHealth = Mathf.Max(1, _unit.Health);
        _unit.HealthChanged += Refresh;
        Refresh(_unit.Health);
    }

    private void OnDestroy()
    {
        if (_unit != null)
            _unit.HealthChanged -= Refresh;
    }

    private void Refresh(int health)
    {
        _fill.fillAmount = (float)health / _maxHealth;
        _text.text = $"{health} / {_maxHealth}";
    }
}