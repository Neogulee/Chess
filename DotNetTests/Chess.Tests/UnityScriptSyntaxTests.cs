using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using NUnit.Framework;


// Views and editor scripts need the Unity engine and are not compiled by Chess.Core.
// This at least parses every script with Unity's C# version so typos in them are caught without a Unity license.
public class UnityScriptSyntaxTests
{
    [Test]
    public void all_unity_scripts_parse_as_csharp9()
    {
        string assets = Path.Combine(find_project_root(), "Assets");
        CSharpParseOptions options = new(LanguageVersion.CSharp9);
        List<string> errors = new();

        foreach (string folder in new[] { "Scripts", "Tests" })
        {
            foreach (string file in Directory.EnumerateFiles(Path.Combine(assets, folder), "*.cs", SearchOption.AllDirectories))
            {
                SyntaxTree tree = CSharpSyntaxTree.ParseText(File.ReadAllText(file), options, file);
                errors.AddRange(tree.GetDiagnostics()
                    .Where(d => d.Severity == DiagnosticSeverity.Error)
                    .Select(d => d.ToString()));
            }
        }

        Assert.That(errors, Is.Empty, string.Join("\n", errors));
    }

    private static string find_project_root()
    {
        DirectoryInfo dir = new(TestContext.CurrentContext.TestDirectory);
        while (dir != null && !(Directory.Exists(Path.Combine(dir.FullName, "Assets"))
                && Directory.Exists(Path.Combine(dir.FullName, "ProjectSettings"))))
            dir = dir.Parent;
        Assert.That(dir, Is.Not.Null, "Unity project root was not found.");
        return dir.FullName;
    }
}
