using System;
using System.Collections.Generic;
using UnityEngine;

namespace HealthExample.Scripts
{
    public class HealthExampleBootstrap : MonoBehaviour
    {
        [SerializeField] private HealthBar _healthBar; 
        private Health _health;
        
        private List<IInitializable> _initializables = new();
        private List<IDisposable> _disposables = new();

        private void Awake()
        {
            _health = new Health(100);
            
            _healthBar.Initialize(_health);

            HealthOverGameMode healthOverGameMode = new HealthOverGameMode(_health);
            DropBustersService dropBustersService = new DropBustersService(_health);

            _disposables.Add(healthOverGameMode);
            _disposables.Add(dropBustersService);
            
            _initializables.Add(healthOverGameMode);
            _initializables.Add(dropBustersService);
        }

        private void Start()
        {
            foreach (IInitializable initializable in _initializables)
                initializable.Initialize();
        }

        private void OnDestroy()
        {
            foreach (IDisposable disposable in _disposables)
                disposable.Dispose();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                _health.Reduce(10);
            }
        }
    }
}