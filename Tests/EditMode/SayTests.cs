using System.Collections.Generic;
using System.IO;
using ITKamianets.Engine.Language.EditorTools;
using NUnit.Framework;
using UnityEngine;

namespace ITKamianets.Engine.Language.Tests
{
	public sealed class SayTests
	{
		static readonly Dictionary<string, string> Game = new Dictionary<string, string> { ["Room"] = "Номер", ["Day {0}"] = "День {0}" };
		static readonly Dictionary<string, string> Kit = new Dictionary<string, string> { ["Room"] = "Кімната", ["Put away"] = "Сховати" };

		[SetUp]
		public void SetUp() => Say.Begin("language-test", Game, Kit);

		[TearDown]
		public void TearDown()
		{
			Say.Use(Language.English);
			Say.Begin("game");
		}

		[Test]
		public void It_AsksTheBookOfTheGameFirst()
		{
			Say.Use(Language.Ukrainian);
			Assert.AreEqual("Номер", Say.It("Room"));
			Assert.AreEqual("Сховати", Say.It("Put away"));
			Assert.AreEqual("День 4", Say.It("Day {0}", 4));
			Assert.AreEqual("Nobody translated this", Say.It("Nobody translated this"));
			Assert.IsNull(Say.It(null));
			Say.Use(Language.English);
			Assert.AreEqual("Room", Say.It("Room"));
		}

		[Test]
		public void Sign_FollowsTheLanguage()
		{
			var sign = new GameObject("Sign", typeof(TextMesh));
			try
			{
				sign.SetActive(false);
				var text = sign.AddComponent<SignText>();
				text.English = "Room   95";
				Say.Use(Language.Ukrainian);
				text.Show();
				Assert.AreEqual("Номер   95", sign.GetComponent<TextMesh>().text);
			}
			finally { Object.DestroyImmediate(sign); }
		}

		[Test]
		public void MissingTexts_FindsASentenceOnce()
		{
			var file = Path.GetTempFileName();
			try
			{
				File.WriteAllText(file, "a(\"Put away\"); b(\"Clean the room\"); c(\"Clean the room\"); d(\"Stain\");");
				CollectionAssert.AreEqual(new[] { "Clean the room" }, MissingTexts.In(new[] { file }, Say.Has));
			}
			finally { File.Delete(file); }
		}
	}
}
