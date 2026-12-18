using System;
using System.Collections.Generic;
using UnityEngine.Localization;
using UnityEngine.UIElements;

namespace Game.UI
{
    public sealed class LocalizedTextBindings : IDisposable
    {
        public const string Table = "UI";

        readonly List<(LocalizedString text, LocalizedString.ChangeHandler handler)> bindings = new();

        public LocalizedString Bind(string key, Action<string> apply)
        {
            var text = new LocalizedString(Table, key);
            LocalizedString.ChangeHandler handler = value => apply(value);
            text.StringChanged += handler;
            bindings.Add((text, handler));
            return text;
        }

        public void Bind(TextElement element, string key)
        {
            Bind(key, value => element.text = value);
        }

        public void Dispose()
        {
            foreach (var (text, handler) in bindings)
            {
                text.StringChanged -= handler;
            }

            bindings.Clear();
        }
    }
}
