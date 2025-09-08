using System.Collections;
using Madduck.Scripts.Health.Views;
using Madduck.Scripts.UI.Health.ViewModels;
using Madduck.Scripts.UIs.Health.Models;
using NUnit.Framework;
using R3;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.TestTools;

namespace Madduck.Scripts.Tests.PlayMode.HealthUI
{
    public class HealthUITest
    {
        [UnityTest]
        public IEnumerator HealthUIInitializeFrontendTest()
        {
            var loadAsset = Addressables.LoadAssetAsync<GameObject>("Assets/Madduck/Prefabs/HealthView.prefab");
            yield return loadAsset;
            var prefab = loadAsset.Result;
            Assert.IsNotNull(prefab);
            Addressables.Release(loadAsset);
            var model = new HealthModel(100);
            var viewModel = new HealthViewModel(model);
            var view = Object.Instantiate(prefab).GetComponent<HealthView>();
            view.SetViewModel(viewModel);
            Assert.AreEqual(100, model.CurrentHealth);
            Assert.AreEqual(100, viewModel.CurrentHealth.CurrentValue);
            Assert.AreEqual(model.CurrentHealth, viewModel.CurrentHealth.CurrentValue);
            yield return null;
        }
    }
}
