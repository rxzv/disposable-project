using TMPro;
using UnityEngine;

namespace HealthExample.Scripts
{
    public class HealthBar : MonoBehaviour
    {
        private Health _health;
        
        [SerializeField] private TMP_Text _valueText;

        public void Initialize(Health health)
        {
            _health = health;

            OnHealthChanged(_health.Value);
            _health.Changed += OnHealthChanged;
        }

        private void OnHealthChanged(float value) =>  _valueText.text = value.ToString();
    }
}