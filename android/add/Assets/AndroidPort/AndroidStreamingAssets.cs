using System.IO;
using System.IO.Compression;
using UnityEngine;

// On Android the bundled data files sit inside the APK, where File and Directory cannot reach them.
// Copy them out once per installed build, so the game reads them the way the desktop build does.
public static class AndroidStreamingAssets
{
#if UNITY_ANDROID && !UNITY_EDITOR
	public static string Root
	{
		get { return Path.Combine(Application.persistentDataPath, "StreamingAssets"); }
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Extract()
	{
		FileInfo apk = new FileInfo(Application.dataPath);
		string stamp = apk.LastWriteTimeUtc.Ticks + " " + apk.Length;
		string marker = Path.Combine(Root, ".extracted");
		if (File.Exists(marker) && File.ReadAllText(marker) == stamp)
		{
			return;
		}
		if (Directory.Exists(Root))
		{
			Directory.Delete(Root, true);
		}
		using (ZipArchive zip = ZipFile.OpenRead(apk.FullName))
		{
			foreach (ZipArchiveEntry entry in zip.Entries)
			{
				// assets/bin is Unity's own data
				if (!entry.FullName.StartsWith("assets/") || entry.FullName.StartsWith("assets/bin/") || entry.Name == "")
				{
					continue;
				}
				string to = Path.Combine(Root, entry.FullName.Substring("assets/".Length));
				Directory.CreateDirectory(Path.GetDirectoryName(to));
				entry.ExtractToFile(to, true);
			}
		}
		File.WriteAllText(marker, stamp);
		Debug.Log("AndroidStreamingAssets: extracted to " + Root);
	}
#else
	public static string Root
	{
		get { return Application.streamingAssetsPath; }
	}
#endif
}
