using System.Threading;
using Cysharp.Threading.Tasks;
using Madduck.Scripts.UI.Health.ViewModels;
using Madduck.Scripts.UIs.Utils;
using PrimeTween;
using R3;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Madduck.Scripts.Health.Views
{
    public class HealthView : MonoBehaviour
    {
        [Title("References")] 
        [SerializeField] private HoldButton decreaseHealthButton;
        [SerializeField] private HoldButton increaseHealthButton;
        [SerializeField] private TMP_Text healthText;
        [SerializeField] private Slider healthSlider;
        [ShowInInspector, ReadOnly] private HealthViewModel _healthViewModel;

        [Title("Tween")] 
        [SerializeField] private TweenSettings sliderChangeTweenSettings;

        private CancellationTokenSource _sliderChangeCts = new();
        private Sequence _sliderChangeSequence;

        [Inject]
        public void SetViewModel(HealthViewModel healthViewModel)
        {
            _healthViewModel = healthViewModel;
            _healthViewModel.AddTo(this);
            Bind();
        }

        private void Bind()
        {
            healthSlider.maxValue = 1;
            healthSlider.value = 0;
            decreaseHealthButton.OnClick
                .AsObservable()
                .Subscribe(_ =>
                _healthViewModel.ChangeHealthCommand.Execute(-1))
                .AddTo(this);
            BindHoldButton(decreaseHealthButton, -1);
            increaseHealthButton.OnClick
                .AsObservable()
                .Subscribe(_ =>
                _healthViewModel.ChangeHealthCommand.Execute(1))
                .AddTo(this);
            BindHoldButton(increaseHealthButton, 1);
            _healthViewModel.HealthPercentage
                .Subscribe(value =>
                {
                    _sliderChangeCts?.Cancel();
                    _sliderChangeCts = new CancellationTokenSource();
                    _sliderChangeSequence.Stop();
                    ChangeHealthSliderAsync(value, _sliderChangeCts.Token).Forget();
                })
                .AddTo(this);
            _healthViewModel.CurrentHealth
                .Subscribe(value => healthText.text = $"{value}/{_healthViewModel.MaxHealth}")
                .AddTo(this);
            _healthViewModel.MaxHealth
                .Subscribe(value =>
                    healthText.text = $"{_healthViewModel.CurrentHealth.CurrentValue}/{value}")
                .AddTo(this);
        }

        private void BindHoldButton(HoldButton holdButton, int amount)
        {
            //increase the value exponentially based on the hold duration
            holdButton.OnHold
                .AsObservable()
                .Subscribe(_ => 
                {
                    var duration = holdButton.holdDuration;
                    var changeAmount = (int)(amount * Mathf.Pow(2, duration));
                    if (changeAmount == 0) changeAmount = amount;
                    _healthViewModel.ChangeHealthCommand.Execute(changeAmount); 
                })
                .AddTo(this);
        }

        private async UniTask ChangeHealthSliderAsync(float targetValue, CancellationToken token = default)
        {
            _sliderChangeSequence = Sequence.Create()
                .Group(Tween.Custom(healthSlider.value, targetValue, sliderChangeTweenSettings,
                    f => healthSlider.value = f));
            await _sliderChangeSequence.ToYieldInstruction().ToUniTask(cancellationToken: token);
        }
    }
}