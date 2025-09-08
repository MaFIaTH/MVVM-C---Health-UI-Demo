using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Madduck.Scripts.UIs.Health.Models;
using R3;
using Sirenix.OdinInspector;
using VContainer;

namespace Madduck.Scripts.UI.Health.ViewModels
{
    [Serializable]
    public class HealthViewModel : IDisposable
    {
        [ShowInInspector, ReadOnly] private HealthModel _model;
        [ShowInInspector, DisplayAsString] private int Hash => GetHashCode();
        
        public ReadOnlyReactiveProperty<int> CurrentHealth { get; private set; }
        public ReadOnlyReactiveProperty<int> MaxHealth { get; private set; }
        public ReadOnlyReactiveProperty<float> HealthPercentage { get; private set;}
        public ReactiveCommand<int> ChangeHealthCommand { get; private set; }
        private IDisposable _bindings;
 
        [Inject]
        public HealthViewModel(HealthModel model)
        {
            _model = model;
            Bind();
        }

        private void Bind()
        {
            var disposableBuilder = Disposable.CreateBuilder();
            CurrentHealth = _model.CurrentHealth
                .Select(x => x)
                .ToReadOnlyReactiveProperty()
                .AddTo(ref disposableBuilder);
            HealthPercentage = _model.CurrentHealth
                .CombineLatest(_model.MaxHealth, (current, max) => (float)current / max)
                .ToReadOnlyReactiveProperty()
                .AddTo(ref disposableBuilder);
            MaxHealth = _model.MaxHealth
                .Select(x => x)
                .ToReadOnlyReactiveProperty()
                .AddTo(ref disposableBuilder);
            ChangeHealthCommand = new ReactiveCommand<int>();
            ChangeHealthCommand.ThrottleFirst(TimeSpan.FromMilliseconds(150)) //Throttled health change to limit spam clicking
                .Subscribe(ChangeHealth) 
                .AddTo(ref disposableBuilder);
            _bindings = disposableBuilder.Build();
        }
        
        private void ChangeHealth(int amount)
        {
            _model.ChangeHealth(amount);
        }

        public void Dispose()
        {
            _bindings.Dispose();
        }
    }
}