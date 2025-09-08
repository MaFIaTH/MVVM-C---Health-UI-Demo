using Madduck.Scripts.Core.LifetimeScopes;
using Madduck.Scripts.Storage;
using Madduck.Scripts.UI.Health.ViewModels;
using VContainer;
using VContainer.Unity;

namespace Madduck.Scripts.Core.Managers
{
    public class HealthUIManager : IStartable
    {
        private readonly PlayerDataManager _playerDataManager;
        private readonly HealthViewFactory _healthViewFactory;

        [Inject]
        public HealthUIManager(PlayerDataManager playerDataManager, HealthViewFactory healthViewFactory)
        {
            _playerDataManager = playerDataManager;
            _healthViewFactory = healthViewFactory;
        }

        public void Start()
        {
            var healthViewModel1 = new HealthViewModel(_playerDataManager.model1);
            var healthViewModel2 = new HealthViewModel(_playerDataManager.model2);
            var hv1 = _healthViewFactory.Create(healthViewModel1);
            hv1.SetViewModel(healthViewModel1);
            var hv2 = _healthViewFactory.Create(healthViewModel2);
            hv2.SetViewModel(healthViewModel2);
        }
    }
}