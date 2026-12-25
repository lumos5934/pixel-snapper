using UnityEditor;
using UnityEngine;

namespace LLib.Pixel
{
    [FilePath(
        "ProjectSettings/PixelSnapSettings.asset",
        FilePathAttribute.Location.ProjectFolder
    )]
    internal class PixelSnapSettings : ScriptableSingleton<PixelSnapSettings>
    {
        public int PixelsPerUnit = 16;
        public KeyCode SnapKey = KeyCode.LeftShift;

        public void Save()
        {
            Save(true);
        }
    }
}