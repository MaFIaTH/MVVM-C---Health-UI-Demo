using System;
using MadDuck.Scripts.Inputs;
using Madduck.Scripts.Storage;
using R3;
using UnityEngine;
using VContainer;

namespace Madduck.Scripts.Core.Controllers
{
    public class HealthUIController : IDisposable
    {
        private readonly PlayerDataManager _playerDataManager;
        private readonly PlayerInputHandler _inputHandler;
        private IDisposable _healthChangeBinding;
	
        [Inject]
        public HealthUIController(PlayerDataManager playerDataManager, PlayerInputHandler inputHandler)
        {
            _playerDataManager = playerDataManager;
            _inputHandler = inputHandler;
            Bind();
        } 
	
        private void Bind()
        {
            //Handle key presses.
            _healthChangeBinding = _inputHandler.ChangeHealth.Subscribe(x =>
            {
                if (x == 0) return; //No change
                ChangeHealth(x);
            });
        }
	
        public void ChangeHealth(int change) //Other classes can call here.
        {
            _playerDataManager.model1.ChangeHealth(change);
            _playerDataManager.model2.ChangeHealth(change);
        }
	
        public void Dispose()
        {
            _healthChangeBinding.Dispose();
        }
    }
}