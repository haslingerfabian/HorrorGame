using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;

namespace GeekGame.Input
{
    public class JoystickMove : MonoBehaviour, IDragHandler, IEndDragHandler
    {
        // Remember turning is with joystick rotate
        // Calculate the h and the v, then give it to PlayerMovement

        public static JoystickMove instance = null;

        public float _speed = 6f;

        [Tooltip("the joystick radius ")]
        public float R = 90f;

        private float _r;

        private Vector2 centerPos;

        private float _h;
        private float _v;

        public float horizontal
        {
            get { return _h; }
        }
        public float vertical
        {
            get { return _v; }
        }

        void Awake()
        {
            if (instance != null)
            {
                Destroy(this.gameObject);
            }
            else
            {
                instance = this;
            }
        }

        void Start()
        {
            _r = 1f * Screen.width / 960f * R; // calculate the scale of screen
            centerPos = GetComponent<RectTransform>().position;
        }

        void SetHAndF(Vector2 pos)
        {
            //Horizontall and Vertical axes
            Vector2 diff = pos - centerPos;
            float distance = diff.magnitude;

            if (distance > _r)
            {
                pos = centerPos + diff / distance * _r;
            }
            GetComponent<RectTransform>().position = pos;

            Vector2 move = pos - centerPos;

            _h = move.normalized.x;
            _v = move.normalized.y;
        }

        public void OnDrag(PointerEventData data)
        {
            Vector2 newPos = new Vector2(data.position.x - 20f, data.position.y - 20f);

            // Clamp the sprite
            SetHAndF(newPos);
        }

        public void OnEndDrag(PointerEventData data)
        {
            GetComponent<RectTransform>().position = centerPos;
            SetHAndF(centerPos);
        }

    }
}