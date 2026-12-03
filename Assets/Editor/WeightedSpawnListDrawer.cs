
using Assets.Scripts.Helpers;
using UnityEditor;
using UnityEngine;

namespace Editor
{
    [CustomPropertyDrawer(typeof(WeightedSpawnList<>))]
    public class WeightedSpawnListDrawer : PropertyDrawer
    {
        private const float Spacing = 2f;

        public override void OnGUI(
            Rect position,
            SerializedProperty property,
            GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);

            var emptyWeight = property.FindPropertyRelative("EmptyWeight");
            var spawns = property.FindPropertyRelative("Spawns");

            float lineHeight = EditorGUIUtility.singleLineHeight;
            float y = position.y;

            // Main foldout.
            Rect rect = new(
                position.x,
                y,
                position.width,
                lineHeight
            );

            property.isExpanded = EditorGUI.Foldout(
                rect,
                property.isExpanded,
                label,
                true
            );

            if (!property.isExpanded)
            {
                EditorGUI.EndProperty();
                return;
            }

            EditorGUI.indentLevel++;

            y += lineHeight + Spacing;

            // Empty weight.
            float emptyHeight = EditorGUI.GetPropertyHeight(
                emptyWeight,
                true
            );

            rect = new(
                position.x,
                y,
                position.width,
                emptyHeight
            );

            EditorGUI.PropertyField(rect, emptyWeight, true);
            y += emptyHeight + Spacing;

            // Empty spawn probability.
            string emptyChanceText = "Empty Spawn Chance: N/A";

            if (TryGetTotalWeight(
                    property,
                    out long totalWeight))
            {
                float emptyChance = spawns.arraySize == 0
                    ? 100f
                    : emptyWeight.intValue / (float)totalWeight * 100f;

                emptyChanceText =
                    $"Empty Spawn Chance: {emptyChance:0.##}%";
            }

            EditorGUI.LabelField(
                new(position.x, y, position.width, lineHeight),
                emptyChanceText,
                EditorStyles.miniBoldLabel
            );

            y += lineHeight + Spacing;

            // Use Unity's built-in array drawer!
            float spawnsHeight = EditorGUI.GetPropertyHeight(
                spawns,
                true
            );

            rect = new(
                position.x,
                y,
                position.width,
                spawnsHeight
            );

            EditorGUI.PropertyField(
                rect,
                spawns,
                true
            );

            EditorGUI.indentLevel--;

            EditorGUI.EndProperty();
        }

        public override float GetPropertyHeight(
            SerializedProperty property,
            GUIContent label)
        {
            float lineHeight = EditorGUIUtility.singleLineHeight;

            if (!property.isExpanded)
                return lineHeight;

            var emptyWeight = property.FindPropertyRelative("EmptyWeight");
            var spawns = property.FindPropertyRelative("Spawns");

            return lineHeight
                   + Spacing
                   + EditorGUI.GetPropertyHeight(emptyWeight, true)
                   + Spacing
                   + lineHeight
                   + Spacing
                   + EditorGUI.GetPropertyHeight(spawns, true);
        }

        internal static bool TryGetTotalWeight(
            SerializedProperty list,
            out long totalWeight)
        {
            var emptyWeight = list.FindPropertyRelative("EmptyWeight");
            var spawns = list.FindPropertyRelative("Spawns");

            totalWeight = emptyWeight.intValue;

            if (emptyWeight.intValue < 0)
                return false;

            for (int i = 0; i < spawns.arraySize; i++)
            {
                var spawn = spawns.GetArrayElementAtIndex(i);
                int weight = spawn.FindPropertyRelative("Weight").intValue;

                if (weight < 0)
                    return false;

                totalWeight += weight;
            }

            return totalWeight is > 0 and <= int.MaxValue;
        }
    }


    [CustomPropertyDrawer(typeof(WeightedSpawn<>))]
    public class WeightedSpawnDrawer : PropertyDrawer
    {
        private const float Spacing = 2f;

        private static readonly GUIContent ItemLabel = new("Item");
        private static readonly GUIContent WeightLabel = new("Weight");

        public override void OnGUI(
            Rect position,
            SerializedProperty property,
            GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);

            var item = property.FindPropertyRelative("Item");
            var weight = property.FindPropertyRelative("Weight");

            float lineHeight = EditorGUIUtility.singleLineHeight;
            float y = position.y;

            // Keep the normal element foldout.
            Rect rect = new(
                position.x,
                y,
                position.width,
                lineHeight
            );

            property.isExpanded = EditorGUI.Foldout(
                rect,
                property.isExpanded,
                label,
                true
            );

            if (property.isExpanded)
            {
                EditorGUI.indentLevel++;
                y += lineHeight + Spacing;

                // Item.
                float itemHeight = EditorGUI.GetPropertyHeight(
                    item,
                    ItemLabel,
                    true
                );

                rect = new(
                    position.x,
                    y,
                    position.width,
                    itemHeight
                );

                EditorGUI.PropertyField(rect, item, ItemLabel, true);
                y += itemHeight + Spacing;

                // Weight.
                float weightHeight = EditorGUI.GetPropertyHeight(
                    weight,
                    WeightLabel,
                    true
                );

                rect = new(
                    position.x,
                    y,
                    position.width,
                    weightHeight
                );

                EditorGUI.PropertyField(rect, weight, WeightLabel, true);
                y += weightHeight + Spacing;

                EditorGUI.indentLevel--;
            }
            else
            {
                y += lineHeight + Spacing;
            }

            // Always show probability, even when the element is collapsed.
            string chanceText = "Chance to be selected: N/A";

            if (TryGetChance(property, weight, out float chance))
            {
                chanceText = $"Chance to be selected: {chance:0.##}%";
            }

            EditorGUI.LabelField(
                new(position.x, y, position.width, lineHeight),
                chanceText,
                EditorStyles.miniBoldLabel
            );

            EditorGUI.EndProperty();
        }

        public override float GetPropertyHeight(
            SerializedProperty property,
            GUIContent label)
        {
            float lineHeight = EditorGUIUtility.singleLineHeight;

            float height = lineHeight + Spacing;

            if (property.isExpanded)
            {
                var item = property.FindPropertyRelative("Item");
                var weight = property.FindPropertyRelative("Weight");

                height += EditorGUI.GetPropertyHeight(item, ItemLabel, true);
                height += Spacing;

                height += EditorGUI.GetPropertyHeight(weight, WeightLabel, true);
                height += Spacing;
            }

            // Probability label.
            height += lineHeight;

            return height;
        }

        private static bool TryGetChance(
            SerializedProperty property,
            SerializedProperty weight,
            out float chance)
        {
            chance = 0f;

            // Find the WeightedSpawnList containing this array element.
            const string arrayPath = ".Spawns.Array.data[";

            int index = property.propertyPath.LastIndexOf(arrayPath);

            if (index < 0)
                return false;

            string listPath = property.propertyPath[..index];

            SerializedProperty list =
                property.serializedObject.FindProperty(listPath);

            if (list == null)
                return false;

            if (!WeightedSpawnListDrawer.TryGetTotalWeight(
                    list,
                    out long totalWeight))
            {
                return false;
            }

            chance = weight.intValue / (float)totalWeight * 100f;

            return true;
        }
    }
}
