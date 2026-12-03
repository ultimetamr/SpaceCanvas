using NUnit.Framework;
using UnityEngine;

namespace SpaceCanvas.ProjectIO.Tests
{
    public sealed class SpaceCanvasLocalizationTests
    {
        private bool hadPreference;
        private int oldPreference;

        [SetUp]
        public void SetUp()
        {
            hadPreference = PlayerPrefs.HasKey(SpaceCanvasLocalization.PreferenceKey);
            oldPreference = PlayerPrefs.GetInt(SpaceCanvasLocalization.PreferenceKey);
            SpaceCanvasLocalization.SetLanguage(SpaceCanvasLanguage.English);
        }

        [TearDown]
        public void TearDown()
        {
            if (hadPreference) PlayerPrefs.SetInt(SpaceCanvasLocalization.PreferenceKey, oldPreference);
            else PlayerPrefs.DeleteKey(SpaceCanvasLocalization.PreferenceKey);
            PlayerPrefs.Save();
        }

        [Test]
        public void EnglishTranslatesCoreEditingLabels()
        {
            Assert.AreEqual("Move", SpaceCanvasLocalization.Localize("移动"));
            Assert.AreEqual("Rotate", SpaceCanvasLocalization.Localize("旋转"));
            Assert.AreEqual("Scale", SpaceCanvasLocalization.Localize("缩放"));
            Assert.AreEqual("Save", SpaceCanvasLocalization.Localize("保存工程"));
        }

        [Test]
        public void LanguageAndFormatsCanSwitchWithoutChangingTheSourceModel()
        {
            SpaceCanvasLocalization.SetLanguage(SpaceCanvasLanguage.Chinese);
            Assert.AreEqual("移动", SpaceCanvasLocalization.Localize("移动"));
            Assert.AreEqual("距离  1.50 m", SpaceCanvasLocalization.Format("layout.distance", 1.5f));

            SpaceCanvasLocalization.SetLanguage(SpaceCanvasLanguage.English);
            Assert.AreEqual("Move", SpaceCanvasLocalization.Localize("移动"));
            Assert.AreEqual("Distance  1.50 m", SpaceCanvasLocalization.Format("layout.distance", 1.5f));
        }
    }
}
