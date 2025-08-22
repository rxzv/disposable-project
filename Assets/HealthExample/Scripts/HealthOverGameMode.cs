using System;
using UnityEngine;

namespace HealthExample.Scripts
{
    public class HealthOverGameMode : IDisposable, IInitializable
    {
        private Health _health;

        public void Initialize()
        {
            _health.Changed += OnHealthChanged;
            Debug.Log("Initialized HealthOverGameMode");
        }
        
        public HealthOverGameMode(Health health)
        {
            _health = health;
        }

        private void OnHealthChanged(float value)
        {
            if (value < 0)
                LooseGame();
        }

        private void LooseGame()
        {
            Debug.Log("LooseGame");
        }
        
        public void Dispose()
        {
            _health.Changed -= OnHealthChanged;
            Debug.Log("Dispose");
        }
    }
}