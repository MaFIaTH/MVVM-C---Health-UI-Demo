using Madduck.Scripts.Core.Controllers;
using Madduck.Scripts.Core.Managers;
using Madduck.Scripts.Health;
using Madduck.Scripts.Health.Views;
using Madduck.Scripts.UI.Health.ViewModels;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Madduck.Scripts.Core.LifetimeScopes
{
    public class HealthLifetimeScope : LifetimeScope
    {
        [SerializeField] private HealthView healthViewPrefab;
        [SerializeField, Key("HealthViewParent")] private Transform healthViewParent;
        
        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterInstance(healthViewPrefab).AsSelf();
            builder.RegisterInstance(healthViewParent).Keyed("HealthViewParent").AsSelf();
            builder.Register<HealthViewFactory>(Lifetime.Scoped).AsSelf();
            builder.Register<HealthUIController>(Lifetime.Scoped).AsSelf();
            builder.RegisterEntryPoint<HealthUIManager>(Lifetime.Scoped);
            builder.RegisterBuildCallback(x =>
            {
                x.Resolve<HealthUIController>(); //resolve once to initialize since no other class depends on it
            });
        }
    }

    public class HealthViewFactory
    {
        private readonly HealthView _prefab;
        private readonly Transform _parent;

        [Inject]
        public HealthViewFactory(
            HealthView prefab, 
            [Key("HealthViewParent")] Transform parent)
        {
            _prefab = prefab;
            _parent = parent;
        }
        
        public HealthView Create(HealthViewModel healthViewModel)
        {
            var instance = Object.Instantiate(_prefab, _parent);
            instance.SetViewModel(healthViewModel);
            return instance;
        }
    }
}
