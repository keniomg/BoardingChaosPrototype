#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(LevelData))]
public class LevelDataInEditor : Editor
{
    private LevelData _levelData;
    private SerializedProperty _gridProperty;

    private void OnEnable()
    {
        _levelData = (LevelData)target;
        _gridProperty = serializedObject.FindProperty("_grid");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.PropertyField(serializedObject.FindProperty("LevelName"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("InitialMoves"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("TargetScore"));

        EditorGUILayout.Space(20);
        EditorGUILayout.LabelField("Игровая сетка (4x8)", EditorStyles.boldLabel);

        for (int y = LevelData.GridHeight - 1; y >= 0; y--)
        {
            EditorGUILayout.BeginHorizontal();

            for (int x = 0; x < LevelData.GridWidth; x++)
                DrawCell(x, y);

            EditorGUILayout.EndHorizontal();
        }

        serializedObject.ApplyModifiedProperties();
    }

    private void DrawCell(int x, int y)
    {
        int index = y * LevelData.GridWidth + x;
        SerializedProperty cellProperty = _gridProperty.GetArrayElementAtIndex(index);

        EditorGUILayout.BeginVertical(GUI.skin.box, GUILayout.Width(100), GUILayout.Height(120));

        EditorGUILayout.LabelField($"[{x},{y}]", EditorStyles.centeredGreyMiniLabel);

        SerializedProperty contentType = cellProperty.FindPropertyRelative("ContentType");
        EditorGUILayout.PropertyField(contentType, GUIContent.none);

        CellContentType currentType = (CellContentType)contentType.enumValueIndex;

        switch (currentType)
        {
            case CellContentType.StaticChair:
                SerializedProperty chairType = cellProperty.FindPropertyRelative("ChairType");
                EditorGUILayout.PropertyField(chairType, GUIContent.none);

                if (chairType.enumValueIndex != 0)
                {
                    SerializedProperty passengerType = cellProperty.FindPropertyRelative("PassengerType");
                    EditorGUILayout.PropertyField(passengerType, new GUIContent("Пассажир"));
                }

                break;

            case CellContentType.None:
                SerializedProperty hasCoin = cellProperty.FindPropertyRelative("HasCoin");
                EditorGUILayout.PropertyField(hasCoin, new GUIContent("Монетка"));

                break;
        }

        EditorGUILayout.EndVertical();
    }
}
#endif