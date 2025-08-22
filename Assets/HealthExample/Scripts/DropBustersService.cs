using System;
using UnityEngine;

namespace HealthExample.Scripts
{
    public class DropBustersService : IInitializable, IDisposable
    {
        private Health _health;

        public DropBustersService(Health health)
        {
            _health = health;
        }
        
        public void Initialize()
        {
            _health.Changed += OnHealthChanged;
            Debug.Log("Initialized DropBustersService");
            
        }

        public void Dispose()
        {
            _health.Changed -= OnHealthChanged;
        }

        private void OnHealthChanged(float value)
        {
            int chance = UnityEngine.Random.Range(0, 100);
            
            if (chance > 50)
                Debug.Log("Drop buster");
        }
    }
}