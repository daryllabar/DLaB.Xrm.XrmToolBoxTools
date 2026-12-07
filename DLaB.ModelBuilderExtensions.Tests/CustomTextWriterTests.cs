using System;
using System.CodeDom;
using System.IO;
using System.Linq;
using FakeItEasy;
using Microsoft.PowerPlatform.Dataverse.ModelBuilderLib;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DLaB.ModelBuilderExtensions.Tests
{
    [TestClass]
    public class CustomTextWriterTests
    {
        [DataTestMethod]
        [DataRow(LineEndingStyle.LF, false)]
        [DataRow(LineEndingStyle.CRLF, false)]
        [DataRow(LineEndingStyle.LF, true)]
        [DataRow(LineEndingStyle.CRLF, true)]
        [DataRow(LineEndingStyle.Default, false)]
        [DataRow(LineEndingStyle.Default, true)]
        public void GeneratedFile_ShouldUseSelectedLineEnding(LineEndingStyle style, bool nullable)
        {
            using (var temp = TempDir.Create())
            {
                var path = Path.Combine(temp.Name, "Generated.cs");
                var settings = new DLaBModelBuilderSettings();
                settings.DLaBModelBuilder.LineEnding = style;
                settings.DLaBModelBuilder.MakeReferenceTypesNullable = nullable;
                settings.DLaBModelBuilder.FilePrefixText = "// first\r\n// second\n// third";
                var generatorType = typeof(DLaBModelBuilderSettings).Assembly.GetType("DLaB.ModelBuilderExtensions.PacModelBuilderCodeGenHack");
                var generator = Activator.CreateInstance(generatorType, settings, null, false, false);
                var services = A.Fake<IServiceProvider>();
                A.CallTo(() => services.GetService(typeof(ICustomizeCodeDomService))).Returns(A.Fake<ICustomizeCodeDomService>());
                var code = new CodeNamespace("Test");
                code.Types.Add(new CodeTypeDeclaration("Example"));
                generatorType.GetMethod("WriteFile").Invoke(generator, new object[] { path, "CS", code, services, false, false });
                if (style != LineEndingStyle.Default)
                {
                    AssertLineEndings(File.ReadAllText(path), style == LineEndingStyle.LF ? "\n" : "\r\n");
                }

                generatorType.GetMethod("MakeConfiguredClassesStatic", new[] { typeof(string) }).Invoke(generator, new object[] { path });
                var result = File.ReadAllText(path);
                AssertLineEndings(result, style == LineEndingStyle.Default ? Environment.NewLine : style == LineEndingStyle.LF ? "\n" : "\r\n");
                Assert.IsTrue(result.Contains("class Example"));
            }
        }

        private static void AssertLineEndings(string text, string newline)
        {
            Assert.IsTrue(text.Contains(newline));
            Assert.IsFalse(text.Replace(newline, "").Contains("\r"));
            Assert.IsFalse(text.Replace(newline, "").Contains("\n"));
        }

        [TestMethod]
        public void UpdateLineForNullablePropertyTypes_Should_AppendNullForgivingOperator_ToSetRelatedEntityValueParameter()
        {
            using (var tempDir = TempDir.Create())
            {
                var outputFile = Path.Combine(tempDir.Name, "Account.cs");
                var sourceLines = File.ReadAllLines(GetAccountFilePath());

                using (var writer = new CustomTextWriter(outputFile, false, false, true, new System.Collections.Generic.List<string>()))
                {
                    foreach (var line in sourceLines)
                    {
                        writer.WriteLine(line);
                    }
                }

                var updatedLines = File.ReadAllLines(outputFile);
                var setRelatedEntityLines = updatedLines.Where(l => l.Contains("SetRelatedEntity<") && !l.EndsWith(" +")).ToList();

                Assert.IsTrue(setRelatedEntityLines.Count > 0, "Expected to find SetRelatedEntity calls in the test file.");
                foreach (var line in setRelatedEntityLines)
                {
                    Assert.IsTrue(line.TrimEnd().EndsWith(", value!);"), $"Expected line to end with ', value!);' but was: {line}");
                }

                Assert.AreEqual(1, updatedLines.Count(l => l.Trim() == @""""", null, value!);"));
                Assert.AreEqual(0, updatedLines.Count(l => l.Trim() == @""""", null, value);"));
            }
        }

        [TestMethod]
        public void UpdateLineForNullablePropertyTypes_WhenMakeReferenceTypesNullableIsFalse_Should_NotModifySetRelatedEntityValueParameter()
        {
            using (var tempDir = TempDir.Create())
            {
                var outputFile = Path.Combine(tempDir.Name, "Account.cs");
                var sourceLines = File.ReadAllLines(GetAccountFilePath());

                using (var writer = new CustomTextWriter(outputFile, false, false, false, new System.Collections.Generic.List<string>()))
                {
                    foreach (var line in sourceLines)
                    {
                        writer.WriteLine(line);
                    }
                }

                var updatedLines = File.ReadAllLines(outputFile);
                var setRelatedEntityLines = updatedLines.Where(l => l.Contains("SetRelatedEntity<") && !l.EndsWith(" +")).ToList();

                Assert.IsTrue(setRelatedEntityLines.Count > 0, "Expected to find SetRelatedEntity calls in the test file.");
                foreach (var line in setRelatedEntityLines)
                {
                    Assert.IsFalse(line.TrimEnd().EndsWith(", value!);"), $"Expected line to NOT end with ', value!);' but was: {line}");
                    Assert.IsTrue(line.TrimEnd().EndsWith(", value);"), $"Expected line to end with ', value);' but was: {line}");
                }

                Assert.AreEqual(0, updatedLines.Count(l => l.Trim() == @""""", null, value!);"));
                Assert.AreEqual(1, updatedLines.Count(l => l.Trim() == @""""", null, value);"));
            }
        }

        private static string GetAccountFilePath()
        {
            // Walk up from the test assembly's output directory to find the solution directory,
            // then locate the DLaB.Xrm.Entities\Entities\Account.cs file used as sample source.
            var dir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "DLaB.Xrm.XrmToolBoxTools.sln")))
            {
                dir = dir.Parent;
            }

            if (dir == null)
            {
                throw new InvalidOperationException("Unable to locate solution directory to find Account.cs test file.");
            }

            var accountFilePath = Path.Combine(dir.FullName, "DLaB.Xrm.Entities", "Entities", "Account.cs");
            if (!File.Exists(accountFilePath))
            {
                throw new FileNotFoundException("Unable to find Account.cs test file.", accountFilePath);
            }

            return accountFilePath;
        }
    }
}
