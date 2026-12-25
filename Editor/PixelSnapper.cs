using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace LLib.Pixel
{
    [InitializeOnLoad]
    internal static class PixelSnapper
    {
        private static bool _isSnapKeyPressed;

        private static readonly Dictionary<int, Vector3> PreviousPositions = new();

        private static PixelSnapSettings PixelSnapSettings => PixelSnapSettings.instance;

        static PixelSnapper()
        {
            SceneView.duringSceneGui += OnSceneGUI;
            EditorApplication.update += OnEditorUpdate;
        }

        private static void OnSceneGUI(SceneView sceneView)
        {
            Event e = Event.current;

            if (e.type == EventType.KeyDown &&
                e.keyCode == PixelSnapSettings.SnapKey)
            {
                _isSnapKeyPressed = true;
                e.Use();
            }

            if (e.type == EventType.KeyUp &&
                e.keyCode == PixelSnapSettings.SnapKey)
            {
                _isSnapKeyPressed = false;
                PreviousPositions.Clear();
                e.Use();
            }

            if (e.type == EventType.Ignore)
            {
                _isSnapKeyPressed = false;
                PreviousPositions.Clear();
            }
        }

        private static void OnEditorUpdate()
        {
            if (!_isSnapKeyPressed)
                return;

            if (Selection.transforms.Length == 0)
                return;

            SnapSelectedObjects();
        }

        private static void SnapSelectedObjects()
        {
            float ppu = Mathf.Max(
                0.0001f,
                PixelSnapSettings.PixelsPerUnit
            );

            foreach (Transform target in Selection.transforms)
            {
                Vector3 position = target.position;
                int id = target.GetInstanceID();

                if (!PreviousPositions.TryGetValue(
                    id,
                    out Vector3 previous))
                {
                    PreviousPositions[id] = position;
                    continue;
                }

                if (position == previous)
                    continue;

                Vector3 snappedPosition = new Vector3(
                    Mathf.Round(position.x * ppu) / ppu,
                    Mathf.Round(position.y * ppu) / ppu,
                    position.z
                );

                if (position != snappedPosition)
                {
                    Undo.RecordObject(target, "Pixel Snap");

                    target.position = snappedPosition;

                    PrefabUtility.RecordPrefabInstancePropertyModifications(
                        target
                    );
                }

                PreviousPositions[id] = target.position;
            }
        }
    }
}
