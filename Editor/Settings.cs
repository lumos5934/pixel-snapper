using UnityEditor;
using UnityEngine;

namespace LLib.PixelSnapper
{
    [FilePath(
        "ProjectSettings/PixelSnapSettings.asset",
        FilePathAttribute.Location.ProjectFolder
    )]
    internal class Settings : ScriptableSingleton<Settings>
    {
        public int PixelsPerUnit = 16;
        public KeyCode SnapKey = KeyCode.LeftShift;

        public void Save()
        {
            Save(true);
        }
    }
}