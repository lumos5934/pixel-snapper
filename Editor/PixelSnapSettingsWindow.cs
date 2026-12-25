using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace LLib.Pixel
{
    public class PixelSnapSettingsWindow : EditorWindow
    {
        [SerializeField]
        private VisualTreeAsset m_VisualTreeAsset = default;

        private IntegerField _inputFieldPPU;
        private Label _txtState;
        private Button _btnChange;

        private bool _isWaitingForKey;

        private static PixelSnapSettings PixelSnapSettings => PixelSnapSettings.instance;

        [MenuItem("Tools/Pixel Snapper Settings")]
        public static void ShowExample()
        {
            PixelSnapSettingsWindow wnd = GetWindow<PixelSnapSettingsWindow>();
            wnd.titleContent = new GUIContent("Pixel Snapper Settings");
        }

        public void CreateGUI()
        {
            m_VisualTreeAsset.CloneTree(rootVisualElement);

            // Query UI elements
            _inputFieldPPU =
                rootVisualElement.Q<IntegerField>("InputField_PPU");

            _txtState =
                rootVisualElement.Q<Label>("Txt_State");

            _btnChange =
                rootVisualElement.Q<Button>("Btn_Change");

            // Initialize values
            _inputFieldPPU.SetValueWithoutNotify(
                Mathf.RoundToInt(PixelSnapSettings.PixelsPerUnit)
            );

            UpdateSnapKeyLabel();

            // Register callbacks
            _inputFieldPPU.RegisterValueChangedCallback(evt =>
            {
                PixelSnapSettings.PixelsPerUnit = Mathf.Max(1, evt.newValue);
                PixelSnapSettings.Save();
            });

            _btnChange.clicked += StartWaitingForKey;

            rootVisualElement.focusable = true;

            rootVisualElement.RegisterCallback<KeyDownEvent>(
                OnKeyDown,
                TrickleDown.TrickleDown
            );
        }

        private void StartWaitingForKey()
        {
            _isWaitingForKey = true;

            _txtState.text = "Press any key...";
            rootVisualElement.Focus();
        }

        private void OnKeyDown(KeyDownEvent evt)
        {
            if (!_isWaitingForKey)
                return;

            if (evt.keyCode == KeyCode.None)
                return;

            PixelSnapSettings.SnapKey = evt.keyCode;
            PixelSnapSettings.Save();

            _isWaitingForKey = false;

            UpdateSnapKeyLabel();

            evt.StopPropagation();
        }

        private void UpdateSnapKeyLabel()
        {
            _txtState.text = $"{{ {FormatKey(PixelSnapSettings.SnapKey)} }}";
        }

        private static string FormatKey(KeyCode key)
        {
            string value = key.ToString();

            for (int i = 1; i < value.Length; i++)
            {
                if (char.IsUpper(value[i]))
                {
                    value = value.Insert(i, " ");
                    i++;
                }
            }

            return value;
        }
    }
}

