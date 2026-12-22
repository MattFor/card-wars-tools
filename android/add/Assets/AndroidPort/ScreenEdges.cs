using UnityEngine;
using UnityEngine.SceneManagement;

// Keeps what a finger hits or an eye reads away from the screen edges: 44 dp at the sides (or the cutout,
// when that is wider), 14 dp at the top and bottom. Full-width frames and side panels still reach the edge.
public static class ScreenEdges
{
	[System.Flags]
	public enum Keep
	{
		Unknown = 0,
		Nothing = 1,
		Sides = 2,
		Ends = 4,
		Placed = 8,
		Opened = 16
	}

	private struct Zoom
	{
		public string path;

		public float factor;

		public Zoom(string path, float factor)
		{
			this.path = path;
			this.factor = factor;
		}
	}

	// Text that is under 1.6 mm high on a phone.
	private static readonly Zoom[] SmallText = new Zoom[]
	{
		new Zoom("Menu UI Panel/G_PlayerStats/PlayerData/PlayerName_Label", 1.15f),
		new Zoom("Menu UI Panel/G_PlayerStats/PlayerData/Rank", 1.15f),
		new Zoom("Menu UI Panel/G_PlayerStats/PlayerData/Rank_Label", 1.15f),
		new Zoom("Menu UI Panel/G_PlayerStats/PlayerData/XP/PlayerXP_Label", 1.15f),
		new Zoom("Menu UI Panel/G_PlayerStats/PlayerData/XP_Label", 1.3f),
		new Zoom("Menu UI Panel/A_0_OptionsMenu/YourID/ID", 1.2f),
		new Zoom("Menu UI Panel/A_1_SettingsAudio/OptionsFrame/VersionNum_Val", 1.3f),
		new Zoom("Battle UI Panel/B/B_1_Landscape Cards/LandscapeCard_1/card/Card_Label", 1.05f),
		new Zoom("Battle UI Panel/B/B_1_Landscape Cards/LandscapeCard_2/card/Card_Label", 1.05f),
		new Zoom("Battle UI Panel/B/B_1_Landscape Cards/LandscapeCard_3/card/Card_Label", 1.05f),
		new Zoom("Battle UI Panel/B/B_1_Landscape Cards/LandscapeCard_4/card/Card_Label", 1.05f),
		new Zoom("Battle UI Panel/M/M_0_PlayerStats/PlayerData/PlayerName_Label", 1.15f),
		new Zoom("Battle UI Panel/M/M_0_PlayerStats/PlayerData/Rank", 1.15f),
		new Zoom("Battle UI Panel/M/M_0_PlayerStats/PlayerData/Rank_Label", 1.15f),
		new Zoom("Battle UI Panel/M/M_0_PlayerStats/PlayerData/XP_Label", 1.3f),
		new Zoom("Battle UI Panel/M/M_0_PlayerStats/PlayerData/XP/PlayerXPToNext_Label", 1.12f),
		new Zoom("Battle UI Panel/M/M_0_PlayerStats/PlayerData/XP/PlayerXP_Label", 1.12f),
		new Zoom("Battle UI Panel/M/M_0_PlayerStats/PlayerData/XP/slash", 1.12f),
		new Zoom("Battle UI Panel/Q/Q_8_PlayersInfo/Q_OpponentInfo/Labels/Turns_Label", 1.25f),
		new Zoom("Battle UI Panel/Q/Q_8_PlayersInfo/Q_Player/Labels/Turns_Label", 1.25f),
		new Zoom("QuestMap_UI_Panel/F_QuestInfo/Opponent/Labels/HP_Label", 1.05f),
		new Zoom("QuestMap_UI_Panel/F_QuestInfo/Player/Labels/HP_Label", 1.05f),
		new Zoom("DeckManager UI Panel/B_0_BuildDeck/TopTabs/Buildings/Label", 1.15f),
		new Zoom("DeckManager UI Panel/B_0_BuildDeck/TopTabs/Creatures/Label", 1.15f),
		new Zoom("DeckManager UI Panel/B_0_BuildDeck/TopTabs/Spells/Label", 1.15f),
		new Zoom("DeckManager UI Panel/B_1_AddPanel/Buttons/BuildingsButton/ScaleRoot/Buildings", 1.15f),
		new Zoom("DeckManager UI Panel/B_1_AddPanel/Buttons/BuildingsButton/ScaleRoot/Buildings_A", 1.15f),
		new Zoom("DeckManager UI Panel/B_1_AddPanel/Buttons/CreaturesButton/ScaleRoot/Creatures", 1.15f),
		new Zoom("DeckManager UI Panel/B_1_AddPanel/Buttons/CreaturesButton/ScaleRoot/Creatures_A", 1.15f),
		new Zoom("DeckManager UI Panel/B_1_AddPanel/Buttons/SpellsButton/ScaleRoot/Spells", 1.15f),
		new Zoom("DeckManager UI Panel/B_1_AddPanel/Buttons/SpellsButton/ScaleRoot/Spells_A", 1.15f)
	};

	// Parts at the bottom and at the top that no anchor holds.
	private static readonly string[] Lower = new string[]
	{
		"Menu UI Panel/9_MainMenuButtons",
		"Battle UI Panel/B/B_1_Landscape Cards",
		"Battle UI Panel/Q/Q_0_CardTray",
		"Battle UI Panel/Q/Q_1_CreatureInfoPanel"
	};

	private static readonly string[] Upper = new string[]
	{
		"Battle UI Panel/Q/Q_3_FloopDescription",
		"Battle UI Panel/Q/Q_6_BuildingDescription",
		"Battle UI Panel/Q/Q_7_SpellDescription",
		"Battle UI Panel/Q/Q_9_AbilityDescription"
	};

	private static float density;

	private static float Density
	{
		get
		{
			if (density == 0f)
			{
#if UNITY_ANDROID && !UNITY_EDITOR
				using (AndroidJavaClass resources = new AndroidJavaClass("android.content.res.Resources"))
				using (AndroidJavaObject system = resources.CallStatic<AndroidJavaObject>("getSystem"))
				using (AndroidJavaObject metrics = system.Call<AndroidJavaObject>("getDisplayMetrics"))
				{
					density = metrics.Get<float>("density");
				}
#else
				density = Screen.dpi / 160f;
#endif
			}
			return density;
		}
	}

	// The same on both sides, because the phone can be turned around.
	public static float Side
	{
		get
		{
			Rect safe = Screen.safeArea;
			return Mathf.Ceil(Mathf.Max(44f * Density, safe.xMin, Screen.width - safe.xMax));
		}
	}

	public static float End
	{
		get
		{
			Rect safe = Screen.safeArea;
			return Mathf.Ceil(Mathf.Max(14f * Density, safe.yMin, Screen.height - safe.yMax));
		}
	}

	public static Rect Inset(UIAnchor anchor, Rect rect)
	{
		if (!Application.isPlaying)
		{
			return rect;
		}
		if (anchor.keep == Keep.Unknown)
		{
			anchor.keep = KeepOf(anchor);
		}
		else if ((anchor.keep & Keep.Placed) == 0)
		{
			anchor.keep |= Keep.Placed;
		}
		else if ((anchor.keep & Keep.Opened) == 0 && !Moves(anchor))
		{
			anchor.keep |= Keep.Opened;
			Open(anchor);
		}
		if ((anchor.keep & Keep.Sides) != 0)
		{
			rect.xMin += Side;
			rect.xMax -= Side;
		}
		if ((anchor.keep & Keep.Ends) != 0)
		{
			rect.yMin += End;
			rect.yMax -= End;
		}
		return rect;
	}

	private static Keep KeepOf(UIAnchor anchor)
	{
		SLOTUIAnchor slot = anchor as SLOTUIAnchor;
		UISprite sprite = anchor.GetComponent<UISprite>();
		bool frame = slot != null && slot.syncWidth && sprite != null && sprite.spriteName != "Frame_Indent";
		// the parts of B_1_AddPanel have anchors of their own
		if (frame || anchor.name == "B_1_AddPanel")
		{
			return Keep.Nothing;
		}
		// the deck pages stand inside a frame that already keeps the distance at the top and bottom
		bool deck = anchor.transform.root.name == "DeckManager UI Panel" || anchor.name == "B_1_BackToMenu";
		return deck ? Keep.Sides : Keep.Sides | Keep.Ends;
	}

	// A page that opens grows from nothing or slides in: its place on the screen is not final yet.
	private static bool Moves(UIAnchor anchor)
	{
		if (anchor.transform.lossyScale.x == 0f)
		{
			return true;
		}
		foreach (UITweener tween in anchor.GetComponentsInParent<UITweener>())
		{
			if (tween.enabled && tween.style == UITweener.Style.Once)
			{
				return true;
			}
		}
		return false;
	}

	// Once per anchor: side panels grow out to the edge again, and so do the touch areas next to it.
	private static void Open(UIAnchor anchor)
	{
		if ((anchor.keep & Keep.Sides) == 0)
		{
			return;
		}
		int x = 0;
		int y = 0;
		switch (anchor.side)
		{
		case UIAnchor.Side.BottomLeft: x = -1; y = -1; break;
		case UIAnchor.Side.Left: x = -1; break;
		case UIAnchor.Side.TopLeft: x = -1; break;
		case UIAnchor.Side.BottomRight: x = 1; y = -1; break;
		case UIAnchor.Side.Right: x = 1; break;
		case UIAnchor.Side.TopRight: x = 1; break;
		default: return;
		}
		Transform touch = anchor.transform;
		if (anchor.name.Contains("SortPanel"))
		{
			Grow(touch.Find("Buttons/Background"), anchor.uiCamera, x);
			touch = touch.Find("Buttons/CloseButton");
		}
		else if (anchor.name == "SortRoot")
		{
			Grow(touch.Find("Lower_Frame"), anchor.uiCamera, x);
			Grow(touch.Find("Lower_BG"), anchor.uiCamera, x);
		}
		foreach (BoxCollider box in touch.GetComponentsInChildren<BoxCollider>(true))
		{
			Reach(box, anchor.uiCamera, x, y);
		}
	}

	private static float PixelsPerUnit(Transform t, Camera camera)
	{
		return Vector3.Distance(camera.WorldToScreenPoint(t.TransformPoint(Vector3.up)), camera.WorldToScreenPoint(t.position));
	}

	private static void Grow(Transform frame, Camera camera, int x)
	{
		float units = Side / PixelsPerUnit(frame.parent, camera);
		frame.localScale += new Vector3(units, 0f, 0f);
		frame.localPosition += new Vector3(x * units * 0.5f, 0f, 0f);
	}

	private static void Reach(BoxCollider box, Camera camera, int x, int y)
	{
		Vector3 half = box.size * 0.5f;
		Vector3 min = camera.WorldToScreenPoint(box.transform.TransformPoint(box.center - half));
		Vector3 max = camera.WorldToScreenPoint(box.transform.TransformPoint(box.center + half));
		float sideGap = (x < 0) ? min.x : (Screen.width - max.x);
		Vector3 unit = camera.WorldToScreenPoint(box.transform.TransformPoint(Vector3.one)) - camera.WorldToScreenPoint(box.transform.position);
		Vector3 grow = Vector3.zero;
		// more than the gap: a button that still slides in is not at its place yet, and past the edge nothing is in the way
		if (x != 0 && sideGap < Side * 1.5f)
		{
			grow.x = Side * 2.5f / Mathf.Abs(unit.x);
		}
		if (y != 0 && min.y < End * 2.5f)
		{
			grow.y = End * 4f / Mathf.Abs(unit.y);
		}
		box.size += grow;
		box.center += new Vector3(x * grow.x * 0.5f, y * grow.y * 0.5f, 0f);
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Watch()
	{
		SceneManager.sceneLoaded += delegate(Scene scene, LoadSceneMode mode)
		{
			foreach (GameObject root in scene.GetRootGameObjects())
			{
				Adjust(root.transform);
			}
		};
	}

	private static Transform Find(Transform root, string path)
	{
		return path.StartsWith(root.name + "/") ? root.Find(path.Substring(root.name.Length + 1)) : null;
	}

	private static void Adjust(Transform root)
	{
		foreach (Zoom zoom in SmallText)
		{
			Transform label = Find(root, zoom.path);
			if (label != null)
			{
				UILabel text = label.GetComponent<UILabel>();
				text.lineWidth = Mathf.CeilToInt(text.lineWidth * zoom.factor);
				text.lineHeight = Mathf.CeilToInt(text.lineHeight * zoom.factor);
				label.localScale = Vector3.Scale(label.localScale, new Vector3(zoom.factor, zoom.factor, 1f));
			}
		}
		foreach (string path in Lower)
		{
			Lift(Find(root, path), 1.1f * End);
		}
		foreach (string path in Upper)
		{
			Lift(Find(root, path), -0.7f * End);
		}
		Widen(root);
		// Next to the player panel, not under it: there it would cover the first button of the deck pages.
		foreach (string path in new string[] { "Menu UI Panel/G_PlayerStats/PlayerData/Trophies", "Battle UI Panel/M/M_0_PlayerStats/PlayerData/Trophies" })
		{
			Transform trophies = Find(root, path);
			if (trophies != null && Screen.width > Screen.height * 1.7f)
			{
				trophies.localPosition = new Vector3(935f, -76f, trophies.localPosition.z);
			}
		}
	}

	// The health of a creature, over its bar.
	public static void Enlarge(Transform bar)
	{
		Transform slash = bar.Find("Slash");
		if (slash == null)
		{
			return;
		}
		Vector3 middle = slash.localPosition;
		foreach (string name in new string[] { "Slash", "CreatureHPValue", "CreatureDEFValue" })
		{
			Transform label = bar.Find(name);
			label.localPosition = middle + (label.localPosition - middle) * 1.5f + new Vector3(0f, 12f, 0f);
			label.localScale = Vector3.Scale(label.localScale, new Vector3(1.5f, 1.5f, 1f));
		}
	}

	// The game was made for 16:9: on a longer screen what slides out stops too early, and the dim layer is too short.
	private static void Widen(Transform root)
	{
		float factor = Screen.width / (Screen.height * 16f / 9f);
		if (root.name != "Battle UI Panel" || factor <= 1f)
		{
			return;
		}
		foreach (TweenPosition tween in root.GetComponentsInChildren<TweenPosition>(true))
		{
			if (Mathf.Abs(tween.from.x) >= 1500f)
			{
				tween.from.x *= factor;
			}
			if (Mathf.Abs(tween.to.x) >= 1500f)
			{
				tween.to.x *= factor;
			}
		}
		Transform dim = root.Find("P/BlackHalfPanel/HalfBlackPanel_CommandCard");
		dim.localScale = Vector3.Scale(dim.localScale, new Vector3(1.1f * factor, 1f, 1f));
	}

	private static void Lift(Transform row, float pixels)
	{
		if (row == null)
		{
			return;
		}
		Camera camera = NGUITools.FindCameraForLayer(row.gameObject.layer);
		if (camera == null)
		{
			return;
		}
		Vector3 up = new Vector3(0f, pixels / PixelsPerUnit(row.parent, camera), 0f);
		foreach (TweenPosition tween in row.GetComponents<TweenPosition>())
		{
			tween.to += up;
		}
		foreach (TweenTransform tween in row.GetComponents<TweenTransform>())
		{
			tween.to.localPosition += up;
		}
		if (pixels > 0f)
		{
			foreach (BoxCollider box in row.GetComponentsInChildren<BoxCollider>(true))
			{
				Reach(box, camera, 0, -1);
			}
		}
	}
}
