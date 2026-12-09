using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Assets.Scripts.Cursors
{
    public class CursorManager : MonoBehaviour
    {
        public static CursorManager Instance { get; private set; }

        [SerializeField] private RectTransform cursorTransform;
        [SerializeField] private float pressedSize;
        
        [Space]
        
        [SerializeField] private CustomCursor[] cursors;

        private Mouse _mouse;
        
        private Image _cursorImage;

        private void Awake()
        {
            if (Instance && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            Instance = this;
            _cursorImage = cursorTransform.GetComponent<Image>();
        }

        public void SetCursor(CustomCursorID id)
        {
#if UNITY_WEBGL
            return;
#endif
            var cursor = cursors.FirstOrDefault(c => c.id == id);
            if (cursor == null) return;

            Cursor.visible = cursor.defaultVisible;
            
            if (cursor.defaultVisible || cursor.sprite == null)
            {
                _cursorImage.enabled = false;
                return;
            }

            _cursorImage.enabled = true;
            _cursorImage.sprite = cursor.sprite;
            
            Vector2 relativePivot = new(
                cursor.sprite.pivot.x / cursor.sprite.rect.width,
                cursor.sprite.pivot.y / cursor.sprite.rect.height
            );
            cursorTransform.pivot = relativePivot;
        }
        
        private void Update()
        {
#if UNITY_WEBGL
            return;
#endif
            
            _mouse = Mouse.current;
            if (_mouse == null) return;
            
            UpdateCursorPosition();
            AnimateOnClick();
        }

        private void UpdateCursorPosition()
        {
            Vector2 mousePosition = _mouse.position.ReadValue();
            if (float.IsNaN(mousePosition.x) || float.IsNaN(mousePosition.y))
                return;
            
            cursorTransform.position = mousePosition;
        }

        private void AnimateOnClick()
        {
            if (_mouse.leftButton.wasPressedThisFrame)
                cursorTransform.localScale = Vector3.one * pressedSize;
            if (_mouse.leftButton.wasReleasedThisFrame)
                cursorTransform.localScale = Vector3.one;
        }
    }
}