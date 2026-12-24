#if UNITY_6000_6
using UnityEngine.UI;

namespace UnityExplorer.Runtime
{
    internal static class Unity6Compatibility
    {
        private static readonly PropertyInfo InputTextGenerator =
            typeof(InputField).GetProperty("cachedInputTextGenerator", BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new MissingMemberException(typeof(InputField).FullName, "cachedInputTextGenerator");

        internal static TextGenerator GetInputTextGenerator(InputField input) =>
            (TextGenerator)InputTextGenerator.GetValue(input);
    }
}
#endif
