using System;
using System.Collections.Generic;
using ITKamianets.Engine.Core;
using UnityEngine;

namespace ITKamianets.Engine.Language
{
	public enum Language { English, Ukrainian }

	/// <summary>
	/// The language of the game. The English text is the key, so code reads as plain English and a missing translation shows
	/// English instead of nothing.
	/// </summary>
	public static class Say
	{
		static string _key = "game.language";
		static IReadOnlyDictionary<string, string>[] _books = new IReadOnlyDictionary<string, string>[0];

		/// <param name="game">The choice of the player is kept under this name.</param>
		/// <param name="ukrainian">Books with the English text as the key. The first one that has a text wins.</param>
		public static void Begin(string game, params IReadOnlyDictionary<string, string>[] ukrainian)
		{
			_key = game + ".language";
			_books = ukrainian;
		}

		public static Language Language { get; private set; }

		/// <summary>Signs in the world listen to this; the screens are drawn again by the game.</summary>
		public static event Action Changed;

		/// <summary>Set before the scene loads to start in this language whatever the player chose (tests, photo tour).</summary>
		public static Language? Fixed;

		/// <summary>The language chosen before, or the one of the device on the first start.</summary>
		public static void Load()
		{
			if (Fixed.HasValue)
			{
				Use(Fixed.Value);
				return;
			}
			var system = Application.systemLanguage == SystemLanguage.Ukrainian ? Language.Ukrainian : Language.English;
			Use(EngineStorage.Current.GetInt(_key, (int)system) == (int)Language.Ukrainian ? Language.Ukrainian : Language.English);
		}

		/// <summary>The player's choice: used now and remembered.</summary>
		public static void Choose(Language language)
		{
			EngineStorage.Current.SetInt(_key, (int)language);
			EngineStorage.Current.Save();
			Use(language);
		}

		public static void Use(Language language)
		{
			Language = language;
			Changed?.Invoke();
		}

		public static string It(string english)
		{
			if (Language != Language.Ukrainian || string.IsNullOrEmpty(english)) return english;
			foreach (var book in _books)
				if (book.TryGetValue(english, out var text)) return text;
			return english;
		}

		/// <summary>True when somebody translated it.</summary>
		public static bool Has(string english)
		{
			foreach (var book in _books)
				if (book.ContainsKey(english)) return true;
			return false;
		}

		/// <summary>A text with places for values: <c>Say.It("Day {0}", 4)</c>.</summary>
		public static string It(string english, params object[] values) => string.Format(It(english), values);
	}
}
