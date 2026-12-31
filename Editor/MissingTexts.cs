using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace ITKamianets.Engine.Language.EditorTools
{
	/// <summary>Finds sentences in the code that have no translation, for a test of the game.</summary>
	public static class MissingTexts
	{
		/// <summary>Sentences and labels start with a capital letter or a value and have a space; names of objects mostly do not.</summary>
		static readonly Regex Sentence = new Regex("^([A-Z]|\\{0\\}|1).*[a-z].* ");
		static readonly Regex Quoted = new Regex("\"((?:[^\"\\\\\r\n]|\\\\.)*)\"");

		public static List<string> In(IEnumerable<string> files, Func<string, bool> known)
		{
			var missing = new List<string>();
			foreach (var file in files)
				foreach (Match match in Quoted.Matches(File.ReadAllText(file)))
				{
					var text = Regex.Unescape(match.Groups[1].Value);
					if (Sentence.IsMatch(text) && !known(text) && !missing.Contains(text)) missing.Add(text);
				}
			return missing;
		}
	}
}
