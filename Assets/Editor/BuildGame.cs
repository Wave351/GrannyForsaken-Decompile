using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Headless build entry point for the restored project:
//   Unity.exe -batchmode -quit -projectPath <project> -executeMethod BuildGame.Windows -logFile build.log
// Add -devbuild for a development player (stack traces with line numbers).
// The output goes to <repo>/Build/Granny Forsaken.exe.
public static class BuildGame
{
	public static void Windows()
	{
		string outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "..", "Build"));
		Directory.CreateDirectory(outDir);
		BuildPlayerOptions options = new BuildPlayerOptions
		{
			scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
			locationPathName = Path.Combine(outDir, "Granny Forsaken.exe"),
			target = BuildTarget.StandaloneWindows64,
			options = (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-devbuild") >= 0) ? BuildOptions.Development : BuildOptions.None
		};
		// Game icon (taken from the original exe) for the exe, window and taskbar.
		Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Icon/GameIcon.png");
		if (icon != null)
		{
			PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Unknown, new Texture2D[] { icon }, IconKind.Any);
		}
		BuildReport report = BuildPipeline.BuildPlayer(options);
		Debug.Log("BUILD RESULT: " + report.summary.result + " errors=" + report.summary.totalErrors + " size=" + report.summary.totalSize);
		if (report.summary.result != BuildResult.Succeeded)
		{
			EditorApplication.Exit(1);
		}
	}
}
