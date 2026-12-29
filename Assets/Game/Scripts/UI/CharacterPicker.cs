using System;
using Game.Core;
using UnityEngine.UIElements;

namespace Game.UI
{
    /// <summary>Who this player is going to be: a portrait, a name, and a button on each side to go to the next one.</summary>
    public sealed class CharacterPicker
    {
        const string PortraitClass = "portrait--";

        readonly VisualElement portrait;
        readonly Label name;
        readonly Action<string> save;

        string shown;

        /// <param name="load">The id saved on this machine; empty before the first choice.</param>
        public CharacterPicker(VisualElement root, Func<string> load, Action<string> save)
        {
            portrait = root.Q<VisualElement>("character-portrait");
            name = root.Q<Label>("character-name");
            this.save = save;
            root.Q<Button>("character-previous").clicked += () => Pick(CharacterChoice.Step(shown, -1));
            root.Q<Button>("character-next").clicked += () => Pick(CharacterChoice.Step(shown, 1));

            var saved = load();
            var id = CharacterChoice.Resolve(saved, UnityEngine.Random.Range(0, CharacterRoster.All.Count));
            if (id == saved)
            {
                Show(id);
            }
            else
            {
                Pick(id);
            }
        }

        void Pick(string id)
        {
            Show(id);
            save(id);
        }

        void Show(string id)
        {
            portrait.RemoveFromClassList(PortraitClass + shown);
            portrait.AddToClassList(PortraitClass + id);
            name.text = CharacterRoster.For(id).Name;
            shown = id;
        }
    }
}
