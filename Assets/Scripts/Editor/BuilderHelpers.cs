using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Slot3x3.EditorTools
{
    /// <summary>Small helpers shared by the scene builder: creating sprites, text, UI elements and wiring serialized fields.</summary>
    public static class BuilderHelpers
    {
        public static readonly Color HudPurple = new Color(0.655f, 0.369f, 0.949f, 1f);

        /// <summary>The font that ships with every Unity install.</summary>
        public static Font BuiltInFont
        {
            get { return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); }
        }

        public static T Load<T>(string path) where T : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                Debug.LogError("Missing asset: " + path);
            }

            return asset;
        }

        /// <summary>
        /// Loads a sprite by its logical art path. All art is drawn from code, so the path only names
        /// which placeholder to use (see <see cref="PlaceholderArt"/>).
        /// </summary>
        public static Sprite LoadSprite(string path)
        {
            return PlaceholderArt.Resolve(path);
        }

        #region world objects
        public static GameObject Child(string name, Transform parent, Vector3 localPosition)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            return go;
        }

        public static SpriteRenderer SpriteObject(string name, Transform parent, Vector3 localPosition, Sprite sprite, int sortingOrder)
        {
            GameObject go = Child(name, parent, localPosition);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = sortingOrder;
            return sr;
        }

        public static TextMesh TextObject(string name, Transform parent, Vector3 localPosition, string text, Font font, Material material,
                                          float characterSize, TextAnchor anchor, TextAlignment alignment, Color color, int sortingOrder)
        {
            GameObject go = Child(name, parent, localPosition);
            var tm = go.AddComponent<TextMesh>();
            tm.font = font;
            tm.text = text;
            tm.fontSize = 50;
            tm.characterSize = characterSize;
            tm.anchor = anchor;
            tm.alignment = alignment;
            tm.color = color;
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = material;
            mr.sortingOrder = sortingOrder;
            return tm;
        }

        public static SceneButton ButtonObject(string name, Transform parent, Vector3 localPosition, Sprite normal, Sprite pressed,
                                               Vector2 colliderSize, Vector2 colliderOffset, bool trigger, int sortingOrder,
                                               bool toggle = false, bool clickOnPress = false)
        {
            SpriteRenderer sr = SpriteObject(name, parent, localPosition, normal, sortingOrder);
            var box = sr.gameObject.AddComponent<BoxCollider2D>();
            box.size = colliderSize;
            box.offset = colliderOffset;
            box.isTrigger = trigger;

            var button = sr.gameObject.AddComponent<SceneButton>();
            button.SetSprites(normal, pressed);
            Set(button, "toggle", toggle);
            Set(button, "clickOnPress", clickOnPress);
            return button;
        }
        #endregion world objects

        #region ui
        public static RectTransform UIRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
                                           Vector2 anchoredPosition, Vector2 sizeDelta)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot;
            rt.anchoredPosition = anchoredPosition;
            rt.sizeDelta = sizeDelta;
            return rt;
        }

        /// <summary>A rect centred in its parent with a fixed size.</summary>
        public static RectTransform UICentered(string name, Transform parent, Vector2 anchoredPosition, Vector2 size)
        {
            return UIRect(name, parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), anchoredPosition, size);
        }

        public static RectTransform UIStretched(string name, Transform parent)
        {
            return UIRect(name, parent, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        }

        public static Image UIImage(RectTransform rect, Sprite sprite, bool raycast = false)
        {
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = raycast;
            return image;
        }

        public static Text UIText(RectTransform rect, string text, Font font, int fontSize, Color color, TextAnchor alignment = TextAnchor.MiddleCenter, Material material = null)
        {
            var label = rect.gameObject.AddComponent<Text>();
            label.text = text;
            label.font = font;
            label.fontSize = fontSize;
            label.color = color;
            label.alignment = alignment;
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            label.raycastTarget = false;
            if (material != null)
            {
                label.material = material;
            }

            return label;
        }
        #endregion ui

        #region serialized fields
        /// <summary>Sets a (private) serialized field of a component by name.</summary>
        public static void Set(Object target, string property, object value)
        {
            var so = new SerializedObject(target);
            SerializedProperty serializedProperty = so.FindProperty(property);
            if (serializedProperty == null)
            {
                Debug.LogError("No serialized field '" + property + "' on " + target.GetType().Name);
                return;
            }

            switch (value)
            {
                case Object objectValue:
                    serializedProperty.objectReferenceValue = objectValue;
                    break;
                case int index:
                    serializedProperty.intValue = index;
                    break;
                case float numberValue:
                    serializedProperty.floatValue = numberValue;
                    break;
                case bool flagValue:
                    serializedProperty.boolValue = flagValue;
                    break;
                case string textValue:
                    serializedProperty.stringValue = textValue;
                    break;
                case Vector3 vector:
                    serializedProperty.vector3Value = vector;
                    break;
                case int[] ints:
                    serializedProperty.arraySize = ints.Length;
                    for (int intIndex = 0; intIndex < ints.Length; intIndex++)
                    {
                        serializedProperty.GetArrayElementAtIndex(intIndex).intValue = ints[intIndex];
                    }

                    break;
                case System.Array array:
                    serializedProperty.arraySize = array.Length;
                    for (int arrayIndex = 0; arrayIndex < array.Length; arrayIndex++)
                    {
                        serializedProperty.GetArrayElementAtIndex(arrayIndex).objectReferenceValue = (Object)array.GetValue(arrayIndex);
                    }

                    break;
                default:
                    Debug.LogError("Unsupported value for " + property);
                    break;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }
        #endregion serialized fields
    }
}
