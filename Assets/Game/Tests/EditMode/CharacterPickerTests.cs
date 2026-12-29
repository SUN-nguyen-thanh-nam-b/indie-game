using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Game.Tests.EditMode
{
    /// <summary>The row of the main menu where a player chooses who to be.</summary>
    public sealed class CharacterPickerTests
    {
        const string Menu = "Assets/Game/UI/MainMenu.uxml";
        const int PortraitSize = 512;

        readonly List<string> saved = new();
        EditorWindow window;

        static IEnumerable<string> Ids => CharacterRoster.All.Select(character => character.Id);

        [SetUp]
        public void SetUp()
        {
            saved.Clear();
            window = ScriptableObject.CreateInstance<EditorWindow>();
            window.ShowPopup();
            AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(Menu).CloneTree(window.rootVisualElement);
        }

        [TearDown]
        public void TearDown() => window.Close();

        [TestCaseSource(nameof(Ids))]
        public void Everybody_has_a_portrait_of_their_own(string id)
        {
            var picture = AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/Game/Art/Textures/characters/portraits/{id}.png");
            Assert.That(picture, Is.Not.Null);
            Assert.That((picture.width, picture.height), Is.EqualTo((PortraitSize, PortraitSize)));

            Open(id);

            Assert.That(Shown(), Is.EqualTo((CharacterRoster.For(id).Name, id)));
        }

        /// <summary>A style sheet that was read before its pictures leaves them out and says nothing.</summary>
        [UnityTest]
        public IEnumerator Portrait_is_there_to_see([ValueSource(nameof(Ids))] string id)
        {
            Open(id);
            var portrait = window.rootVisualElement.Q("character-portrait");
            for (var frame = 0; frame < 20 && portrait.resolvedStyle.backgroundImage.texture == null; frame++)
            {
                window.Repaint();
                yield return null;
            }

            Assert.That(portrait.resolvedStyle.width, Is.GreaterThan(0f), "the window has been laid out");
            Assert.That(AssetDatabase.GetAssetPath(portrait.resolvedStyle.backgroundImage.texture), Does.EndWith($"/{id}.png"));
        }

        [TestCase("henrik", "character-next", "linh")]
        [TestCase("linh", "character-next", "marta")]
        [TestCase("linh", "character-previous", "henrik")]
        public void A_button_goes_on_to_the_next_one_and_saves(string before, string button, string after)
        {
            Open(before);
            Press(button);

            Assert.That(Shown(), Is.EqualTo((CharacterRoster.For(after).Name, after)));
            Assert.That(saved, Is.EqualTo(new[] { after }));
        }

        [TestCase("")]
        [TestCase(null)]
        public void A_first_visit_saves_somebody_at_once(string nothing)
        {
            Open(nothing);

            Assert.That(saved, Has.Count.EqualTo(1));
            Assert.That(Ids, Does.Contain(saved[0]));
            Assert.That(Shown().id, Is.EqualTo(saved[0]));
        }

        [Test]
        public void Somebody_unknown_becomes_the_first()
        {
            Open("nobody");

            Assert.That(Shown().id, Is.EqualTo("linh"));
            Assert.That(saved, Is.EqualTo(new[] { "linh" }));
        }

        [Test]
        public void Opening_the_menu_again_changes_nothing()
        {
            Open("kofi");

            Assert.That(saved, Is.Empty);
        }

        [Test]
        public void Nobody_changes_while_the_row_is_locked()
        {
            Open("kofi");
            window.rootVisualElement.Q("character").SetEnabled(false);
            Press("character-next");

            Assert.That(Shown().id, Is.EqualTo("kofi"));
            Assert.That(saved, Is.Empty);
        }

        void Open(string id) => new CharacterPicker(window.rootVisualElement, () => id, saved.Add);

        /// <summary>As the Enter key does on the button that has the focus.</summary>
        void Press(string button)
        {
            var target = window.rootVisualElement.Q<Button>(button);
            Assert.That(target.focusable, Is.True, "can be reached with the keyboard");
            using var enter = NavigationSubmitEvent.GetPooled();
            enter.target = target;
            target.SendEvent(enter);
        }

        (string name, string id) Shown()
        {
            var classes = window.rootVisualElement.Q("character-portrait").GetClasses().Where(name => name.StartsWith("portrait--")).ToArray();
            Assert.That(classes, Has.Length.EqualTo(1));
            return (window.rootVisualElement.Q<Label>("character-name").text, classes[0]["portrait--".Length..]);
        }
    }
}
