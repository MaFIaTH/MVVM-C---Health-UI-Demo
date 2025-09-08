using Madduck.Scripts.Core.Managers;
using MadDuck.Scripts.Inputs;
using Madduck.Scripts.Storage;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Madduck.Scripts.Core.LifetimeScopes
{
    public class ProjectLifetimeScope : LifetimeScope
    {
        [SerializeField] private PlayerInputHandler playerInputHandler;
        [SerializeField] private PlayerDataManager playerDataManager;
        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterInstance(playerInputHandler);
            builder.RegisterInstance(playerDataManager);
        }
    }
}
