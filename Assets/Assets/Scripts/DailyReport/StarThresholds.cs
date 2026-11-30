using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "NewStarThresholds", menuName = "ScriptableObjects/StarThresholds")]
public class StarThresholds : ScriptableObject
{
    [Header("Thresholds")]
    public List<float> thresholds = new();

    [Header("Letter Texts"), TextArea(3,10)]
    public List<string> letterTexts = new();
}
