using System;
using UnityEngine;

namespace Assets.Scripts.DailyReport
{
    [CreateAssetMenu(fileName = "New Star Thresholds", menuName = "ScriptableObjects/Star Thresholds")]
    public class StarThresholds : ScriptableObject
    {
        public StarThreshold[] Stars;
    }

    [Serializable]
    public class StarThreshold
    {
        public int Threshold;
        [TextArea(3, 10)] public string Letter;
        public Sprite Sprite;
    }
}