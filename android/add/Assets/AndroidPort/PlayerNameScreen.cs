using Multiplayer;
using UnityEngine;

// "Change Name": the port's transfer-code screen with a name in its box. Only its button saves the name;
// closing the on-screen keyboard does not.
public partial class TransferCodeScreen
{
	// Turns the unused age-reset button of the options panel into "Change Name".
	public static void AddNameButton(OptionsScript settings, GameObject button)
	{
		Vector3 size = new Vector3(700f, 160f, 1f);
		button.transform.localPosition = new Vector3(-11f, -328f, 0f);
		button.transform.Find("Art").localScale = size;
		button.GetComponent<BoxCollider>().size = size;
		button.GetComponentInChildren<UILabel>(true).text = "Change Name";
		Object.DestroyImmediate(button.GetComponent<UIButtonMessage>());
		button.AddComponent<NGUIClickRelay>().onClick = delegate
		{
			TransferCodeScreen screen = Get(settings);
			if (screen != null)
			{
				screen.OpenChangeName();
			}
		};
		button.SetActive(true);
	}

	private void OpenChangeName()
	{
		if (busy)
		{
			return;
		}
		enterMode = false;
		Show();
		title.text = "Change Name";
		SetInputEditable(true);
		input.maxChars = 40;
		input.label.lineWidth = 760;
		input.text = PlayerInfoScript.GetInstance().MPPlayerName;
		enterButton.SetActive(true);
		enterLabel.text = "Save";
		SetDesc("Other players see this name.\nUse 3 to 20 characters.", false);
	}

	private void SaveName()
	{
		if (busy)
		{
			return;
		}
		input.selected = false;
		// the server joins the words the same way
		string name = string.Join(" ", input.text.Split((char[])null, System.StringSplitOptions.RemoveEmptyEntries));
		// the save file does not escape the name: a quote or a backslash must never get into it
		string problem = (name.Length < 3 || name.Length > 20) ? "length" : ((name.IndexOfAny("/\\:*?\"<>|;%^&(){}[]".ToCharArray()) >= 0) ? "characters" : null);
		if (problem != null)
		{
			SetDesc(Refusal(name, problem), true);
			return;
		}
		busy = true;
		SetDesc("Saving...", false);
		PlayerInfoScript info = PlayerInfoScript.GetInstance();
		// the server stores the multiplayer deck with the name: send the same deck and leader as PlayerDeckManager.UpdateMPDeck
		Deck deck = info.DeckManager.Decks[info.SelectedMPDeck];
		LeaderItem leader = LeaderManager.Instance.GetLeader(info.MPDeckLeaderID) ?? deck.Leader;
		Multiplayer.Multiplayer.CreateMultiplayerUser(SessionManager.GetInstance().theSession, name, leader.Form.IconAtlas, deck.MPDeckSerialize(), deck.SumOfAllLevels(), deck.MPLandscapeSerialize(), leader.Form.ID, leader.Rank, info.DeckManager.GetHighestLeaderRank(), delegate(MultiplayerData data, ResponseFlag flag)
		{
			busy = false;
			if (flag == ResponseFlag.Success)
			{
				info.MPPlayerName = name;
				info.Save();
				input.text = name;
				SetDesc("Saved.", false);
			}
			else if (flag == ResponseFlag.Invalid)
			{
				var reply = MiniJSON.Json.Deserialize(TFServer.LastErrorText) as System.Collections.Generic.Dictionary<string, object>;
				object reason = null;
				if (reply != null)
				{
					reply.TryGetValue("reason", out reason);
				}
				SetDesc(Refusal(name, reason as string), true);
			}
			else
			{
				SetDesc("The server did not answer.\nCheck your connection.", true);
			}
		});
	}

	// The reasons are the server's words.
	private static string Refusal(string name, string reason)
	{
		switch (reason)
		{
		case "length":
			return (name.Length > 20) ? "That name is too long.\nUse at most 20 characters." : "That name is too short.\nUse at least 3 characters.";
		case "characters":
			return "That name is not allowed.\nUse letters and numbers.";
		case "taken":
			return "That name is taken.\nTry a different one.";
		default:
			return "That name is taken or not allowed. Try a different one.";
		}
	}
}
