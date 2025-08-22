using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    public event Action<float> Changed;

    public Health(float value)
    {
        Value = value;
    }
    
    public float Value { get; private set; }

    public void Reduce(float value)
    {
        if (value < 0)
        {
            Debug.LogError(nameof(value));
            return;
        }
        Value -= value;
        Changed?.Invoke(Value);
    }   
}
