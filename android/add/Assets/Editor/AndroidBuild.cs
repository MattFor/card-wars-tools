using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

// Batch-mode entry point: unity build --target Android --execute-method AndroidBuild.Build
public static class AndroidBuild
{
	static string Env(string name, string fallback)
	{
		string v = Environment.GetEnvironmentVariable(name);
		return string.IsNullOrEmpty(v) ? fallback : v;
	}

	public static void Build()
	{
		string[] args = Environment.GetCommandLineArgs();
		int i = Array.IndexOf(args, "-buildOutput");
		string output = i >= 0 && i + 1 < args.Length ? args[i + 1] : Env("CARD_WARS_APK", "card-wars.apk");

		PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
		// decompiled code builds types by name: keep everything the linker may keep
		PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android, ManagedStrippingLevel.Minimal);
		AndroidArchitecture abis = AndroidArchitecture.ARM64;
		if (Env("CARD_WARS_ABIS", "arm64").Contains("x86_64"))
		{
			abis |= AndroidArchitecture.X86_64;
		}
		PlayerSettings.Android.targetArchitectures = abis;
		// the save kit needs Android 8
		PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
		// Android refuses an update with a lower number; the port itself stays at 1
		PlayerSettings.Android.bundleVersionCode = 4;
		PlayerSettings.Android.useCustomKeystore = true;
		PlayerSettings.Android.keystoreName = Env("CARD_WARS_KEYSTORE", "card-wars.jks");
		PlayerSettings.Android.keystorePass = Env("CARD_WARS_KEYSTORE_PASS", "android");
		PlayerSettings.Android.keyaliasName = Env("CARD_WARS_KEY_ALIAS", "cardwars");
		PlayerSettings.Android.keyaliasPass = Env("CARD_WARS_KEYSTORE_PASS", "android");
		EditorUserBuildSettings.buildAppBundle = false;

		BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
		{
			scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
			locationPathName = output,
			target = BuildTarget.Android,
			targetGroup = BuildTargetGroup.Android,
			options = Env("CARD_WARS_DEVELOPMENT", "") == "1" ? BuildOptions.Development : BuildOptions.None,
		});
		UnityEngine.Debug.Log("AndroidBuild: " + report.summary.result + ", " + report.summary.totalErrors + " errors, " + report.summary.totalSize + " bytes");
		EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
	}
}
