using System;
using UnityEngine;

namespace Assets.Scripts.Cursors
{
    [Serializable]
    public class CustomCursor
    {
        public CustomCursorID id;
        public Sprite sprite;
        public bool defaultVisible;
    }
}