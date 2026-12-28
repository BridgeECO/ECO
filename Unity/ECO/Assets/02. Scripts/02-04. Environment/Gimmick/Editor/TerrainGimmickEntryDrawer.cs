using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(TerrainGimmickEntry))]
public class TerrainGimmickEntryDrawer : PropertyDrawer
{
    // 드로어가 GUIContent 라벨을 직접 주면 필드의 [Tooltip]이 뜨지 않아 툴팁을 여기서 넘긴다.
    private const string BELT_SPEED_TOOLTIP = "벨트가 미는 추가 속도. 벨트 위에서 걸을 때 더해지는 값과 점프할 때 공중으로 한 번 넘어가는 값, 옆면에 붙어 벽타기 하는 동안 세로로 더해지는 값도 이 값이다. 다만 벨트 위에서 미는 쪽과 반대로 걸으면 절반만 더해지고, 이때 점프하면 넘어가는 값도 절반이다. 음수면 반대쪽으로 민다.";

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        SerializedProperty gimmickDataProperty = property.FindPropertyRelative("_gimmickData");
        SerializedProperty changeSpriteProperty = property.FindPropertyRelative("_changeSprite");
        SerializedProperty moveSpeedProperty = property.FindPropertyRelative("_moveSpeed");
        SerializedProperty waypointsProperty = property.FindPropertyRelative("_waypoints");
        SerializedProperty beltSpeedProperty = property.FindPropertyRelative("_beltSpeed");

        float lineHeight = EditorGUIUtility.singleLineHeight;
        float spacing = EditorGUIUtility.standardVerticalSpacing;

        Rect currentRect = new Rect(position.x, position.y, position.width, lineHeight);
        EditorGUI.PropertyField(currentRect, gimmickDataProperty, label);

        if (IsImageChangeGimmick(gimmickDataProperty))
        {
            currentRect.y += lineHeight + spacing;
            EditorGUI.PropertyField(currentRect, changeSpriteProperty, new GUIContent("Change Sprite"));
        }

        if (IsPathMoveTerrainGimmick(gimmickDataProperty))
        {
            currentRect.y += lineHeight + spacing;
            EditorGUI.PropertyField(currentRect, moveSpeedProperty, new GUIContent("Move Speed"));

            currentRect.y += lineHeight + spacing;
            float waypointsHeight = EditorGUI.GetPropertyHeight(waypointsProperty, true);
            currentRect.height = waypointsHeight;
            EditorGUI.PropertyField(currentRect, waypointsProperty, new GUIContent("Waypoints"), true);
        }

        if (IsConveyorBeltGimmick(gimmickDataProperty))
        {
            currentRect.y += currentRect.height + spacing;
            currentRect.height = lineHeight;
            EditorGUI.PropertyField(currentRect, beltSpeedProperty, new GUIContent("Belt Speed", BELT_SPEED_TOOLTIP));
        }

        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        SerializedProperty gimmickDataProperty = property.FindPropertyRelative("_gimmickData");
        SerializedProperty waypointsProperty = property.FindPropertyRelative("_waypoints");

        float lineHeight = EditorGUIUtility.singleLineHeight;
        float spacing = EditorGUIUtility.standardVerticalSpacing;

        float height = lineHeight;

        if (IsImageChangeGimmick(gimmickDataProperty))
        {
            height += lineHeight + spacing;
        }

        if (IsPathMoveTerrainGimmick(gimmickDataProperty))
        {
            height += lineHeight + spacing;
            height += EditorGUI.GetPropertyHeight(waypointsProperty, true) + spacing;
        }

        if (IsConveyorBeltGimmick(gimmickDataProperty))
        {
            height += lineHeight + spacing;
        }
        return height;
    }

    private bool IsImageChangeGimmick(SerializedProperty gimmickDataProperty)
    {
        if (gimmickDataProperty.objectReferenceValue == null)
        {
            return false;
        }

        return gimmickDataProperty.objectReferenceValue is ImageChangeGimmickSO;
    }

    private bool IsPathMoveTerrainGimmick(SerializedProperty gimmickDataProperty)
    {
        if (gimmickDataProperty.objectReferenceValue == null)
        {
            return false;
        }

        return gimmickDataProperty.objectReferenceValue is PathMoveTerrainGimmickSO;
    }

    private bool IsConveyorBeltGimmick(SerializedProperty gimmickDataProperty)
    {
        if (gimmickDataProperty.objectReferenceValue == null)
        {
            return false;
        }

        return gimmickDataProperty.objectReferenceValue is ConveyorBeltGimmickSO;
    }
}
