using System.Collections;
using Cysharp.Threading.Tasks;
using Madduck.Scripts.UI.Health.ViewModels;
using Madduck.Scripts.UIs.Health.Models;
using NUnit.Framework;
using R3;
using UnityEngine;
using UnityEngine.TestTools;

namespace Madduck.Scripts.Tests.EditMode.HealthUI
{
    public class HealthUITest
    {
        [Test]
        public void HealthUIInitializeBackendTest()
        {
            var model = new HealthModel(100);
            var viewModel = new HealthViewModel(model);
            Assert.AreEqual(100, model.CurrentHealth.CurrentValue);
            Assert.AreEqual(100, viewModel.CurrentHealth.CurrentValue);
            Assert.AreEqual(model.CurrentHealth.CurrentValue, viewModel.CurrentHealth.CurrentValue);
        }
        
        [Test]
        public void HealthUIChangeHealthBackendTest()
        {
            var model = new HealthModel(100);
            var viewModel = new HealthViewModel(model);
            model.ChangeHealth(-20);
            Assert.AreEqual(80, viewModel.CurrentHealth.CurrentValue);
            Assert.AreEqual(80, model.CurrentHealth.CurrentValue);
            Assert.AreEqual(model.CurrentHealth.CurrentValue, viewModel.CurrentHealth.CurrentValue);
        }
        
        [Test]
        public void HealthUIChangeHealthOverflowBackendTest()
        {
            var model = new HealthModel(100);
            var viewModel = new HealthViewModel(model);
            model.ChangeHealth(-1000);
            Assert.AreEqual(0, viewModel.CurrentHealth.CurrentValue);
            Assert.AreEqual(0, model.CurrentHealth.CurrentValue);
            Assert.AreEqual(model.CurrentHealth.CurrentValue, viewModel.CurrentHealth.CurrentValue);
            model.ChangeHealth(1000);
            Assert.AreEqual(100, viewModel.CurrentHealth.CurrentValue);
            Assert.AreEqual(100, model.CurrentHealth.CurrentValue);
            Assert.AreEqual(model.CurrentHealth.CurrentValue, viewModel.CurrentHealth.CurrentValue);
        }
        
    }
}
