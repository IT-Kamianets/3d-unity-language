using UnityEngine;

namespace ITKamianets.Engine.Language
{
	/// <summary>A sign in the world that follows the language. A line may be a name and a price with three spaces between them.</summary>
	[RequireComponent(typeof(TextMesh))]
	public sealed class SignText : MonoBehaviour
	{
		const string Gap = "   ";
		[TextArea] public string English;

		void OnEnable()
		{
			Say.Changed += Show;
			Show();
		}

		void OnDisable() => Say.Changed -= Show;

		public void Show()
		{
			var lines = Say.It(English).Split('\n');
			for (var i = 0; i < lines.Length; i++)
			{
				var gap = lines[i].IndexOf(Gap, System.StringComparison.Ordinal);
				if (gap > 0) lines[i] = Say.It(lines[i].Substring(0, gap)) + lines[i].Substring(gap);
			}
			GetComponent<TextMesh>().text = string.Join("\n", lines);
		}
	}
}
