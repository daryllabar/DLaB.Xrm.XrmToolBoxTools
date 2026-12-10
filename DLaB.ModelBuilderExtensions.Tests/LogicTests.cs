using DLaB.EarlyBoundGeneratorV2;
using DLaB.EarlyBoundGeneratorV2.Settings;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Text.Json;

namespace DLaB.ModelBuilderExtensions.Tests
{
    [TestClass]
    public class LogicTests
    {
        private static readonly EarlyBoundGeneratorConfig Config = CreateConfig();
        private readonly Logic _sut = new Logic(Config);

        [TestMethod]
        public void UpdateBuilderSettingsJson_ShouldCreateFile_WhenNoFileExists()
        {
            _sut.UpdateBuilderSettingsJson();
            var settings = File.ReadAllLines(Path.Combine(Config.RootPath, "builderSettings.json"));
            var expected = TestProject.GetResourceText("Resources.DefaultBuilderSettings.json").Split(new []{Environment.NewLine}, StringSplitOptions.None);
            for (var i = 0; i < settings.Length; i++)
            {
                var line = settings[i];
                Assert.AreEqual(expected[i].Trim(), line.Trim(), $"Line {i+1} does not match the expected!");
            }
        }

        [DataTestMethod]
        [DataRow(LineEndingStyle.Default)]
        [DataRow(LineEndingStyle.LF)]
        [DataRow(LineEndingStyle.CRLF)]
        public void LineEnding_ShouldRoundTripAndApplyToBuilderSettings(LineEndingStyle style)
        {
            using (var temp = TempDir.Create())
            {
                var config = EarlyBoundGeneratorConfig.GetDefault();
                config.RootPath = temp.Name;
                config.ExtensionConfig.LineEnding = style;
                var xmlPath = Path.Combine(temp.Name, "settings.xml");
                config.Save(xmlPath);
                var loaded = EarlyBoundGeneratorConfig.Load(xmlPath);
                loaded.RootPath = temp.Name;
                Assert.AreEqual(style, loaded.ExtensionConfig.LineEnding);

                var logic = new Logic(loaded);
                logic.UpdateBuilderSettingsJson();
                var path = loaded.SettingsTemplatePath;
                var json = File.ReadAllText(path);
                Assert.AreEqual(style, JsonSerializer.Deserialize<DLaBModelBuilderSettings>(json).DLaBModelBuilder.LineEnding);
                if (style != LineEndingStyle.Default)
                {
                    AssertLineEndings(json, style == LineEndingStyle.LF ? "\n" : "\r\n");
                }

                logic.RemoveXrmToolBoxPluginPath();
                json = File.ReadAllText(path);
                Assert.AreEqual(style, JsonSerializer.Deserialize<DLaBModelBuilderSettings>(json).DLaBModelBuilder.LineEnding);
                AssertLineEndings(json, style == LineEndingStyle.Default ? Environment.NewLine : style == LineEndingStyle.LF ? "\n" : "\r\n");
            }
        }

        [TestMethod]
        public void LineEnding_ShouldDefaultForOlderXmlAndJson()
        {
            using (var temp = TempDir.Create())
            {
                var config = EarlyBoundGeneratorConfig.GetDefault();
                var path = Path.Combine(temp.Name, "settings.xml");
                config.Save(path);
                File.WriteAllText(path, File.ReadAllText(path).Replace("<LineEnding>Default</LineEnding>", ""));
                Assert.AreEqual(LineEndingStyle.Default, EarlyBoundGeneratorConfig.Load(path).ExtensionConfig.LineEnding);
                Assert.AreEqual(LineEndingStyle.Default, JsonSerializer.Deserialize<DLaBModelBuilderSettings>("{\"dLaB.ModelBuilder\":{}}").DLaBModelBuilder.LineEnding);
            }
        }

        private static void AssertLineEndings(string text, string newline)
        {
            Assert.IsTrue(text.Contains(newline));
            Assert.IsFalse(text.Replace(newline, "").Contains("\r"));
            Assert.IsFalse(text.Replace(newline, "").Contains("\n"));
        }

        private static EarlyBoundGeneratorConfig CreateConfig()
        {
            var config = EarlyBoundGeneratorConfig.GetDefault();
            config.RootPath = Path.Combine(Path.GetTempPath(), nameof(LogicTests));
            return config;
        }
    }
}
