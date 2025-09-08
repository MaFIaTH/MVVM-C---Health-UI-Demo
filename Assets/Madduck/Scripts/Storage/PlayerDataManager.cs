using System;
using Madduck.Scripts.UIs.Health.Models;
using UnityEngine;

namespace Madduck.Scripts.Storage
{
    [CreateAssetMenu(menuName = "Madduck/Scripts/Managers/PlayerDataManager")]
    public class PlayerDataManager : ScriptableObject, IDisposable
    {
        [SerializeReference] public HealthModel model1 = new(100);
        [SerializeReference] public HealthModel model2 = new(100);
        
        public void Dispose()
        {
            model1.Dispose();
            model2.Dispose();
        }
    }
}