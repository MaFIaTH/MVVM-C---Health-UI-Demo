using System;
using R3;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Madduck.Scripts.UIs.Health.Models
{
    [Serializable]
    public class HealthModel : IDisposable
    {
        [field: SerializeField] public SerializableReactiveProperty<int> CurrentHealth { get; private set; }
        [field: SerializeField] public SerializableReactiveProperty<int> MaxHealth { get; private set; }
        
        [ShowInInspector, DisplayAsString] private int Hash => GetHashCode();
        
        public HealthModel(){}
        public HealthModel(int maxHealth)
        {
            MaxHealth = new SerializableReactiveProperty<int>(maxHealth);
            CurrentHealth = new SerializableReactiveProperty<int>(maxHealth);
        }
        
        public void ChangeHealth(int amount)
        {
            var newHealth = CurrentHealth.Value + amount;
            newHealth= Mathf.Clamp(newHealth, 0, MaxHealth.Value);
            CurrentHealth.Value = newHealth;
        }
        
        public void Dispose()
        {
            CurrentHealth.Dispose();
            MaxHealth.Dispose();
        }
    }
}