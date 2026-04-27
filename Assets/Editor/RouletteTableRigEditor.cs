using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(RouletteTableRig))]
public sealed class RouletteTableRigEditor : Editor
{
    private string _lastMessage;
    private MessageType _lastMessageType = MessageType.Info;

    public override void OnInspectorGUI()
    {
        var rig = (RouletteTableRig)target;

        serializedObject.Update();
        EditorGUI.BeginChangeCheck();
        DrawDefaultInspector();
        var inspectorChanged = EditorGUI.EndChangeCheck();
        serializedObject.ApplyModifiedProperties();

        if (inspectorChanged)
        {
            rig.RefreshCalibrationPreviewIfActive();
            EditorUtility.SetDirty(rig);
            SceneView.RepaintAll();
        }

        EditorGUILayout.Space(8f);
        EditorGUILayout.LabelField("Calibration Preview", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Use this to preview the exact final landing pose without entering play mode. " +
            "Pick a preview pocket label, press Preview, then tune radius/height/angle fields while the ghost ball is visible.",
            MessageType.Info);

        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button($"Preview Pocket {rig.PreviewPocketLabel}"))
            {
                RecordPreviewUndo(rig);
                if (rig.TryApplyCalibrationPreview(out var message))
                {
                    EditorUtility.SetDirty(rig);
                    SetMessage(message, MessageType.Info);
                }
                else
                {
                    SetMessage(message, MessageType.Warning);
                }

                SceneView.RepaintAll();
            }

            if (GUILayout.Button("Restore Wheel"))
            {
                RecordPreviewUndo(rig);
                rig.ClearCalibrationPreview(true);
                EditorUtility.SetDirty(rig);
                SceneView.RepaintAll();
                SetMessage("Calibration preview cleared and wheel rotation restored.", MessageType.Info);
            }
        }

        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("Clear Ghost Only"))
            {
                RecordPreviewUndo(rig);
                rig.ClearCalibrationPreview(false);
                EditorUtility.SetDirty(rig);
                SceneView.RepaintAll();
                SetMessage("Calibration preview cleared; wheel pose kept.", MessageType.Info);
            }
        }

        if (!string.IsNullOrWhiteSpace(_lastMessage))
        {
            EditorGUILayout.HelpBox(_lastMessage, _lastMessageType);
        }
    }

    private void SetMessage(string message, MessageType messageType)
    {
        _lastMessage = string.IsNullOrWhiteSpace(message) ? "Done." : message;
        _lastMessageType = messageType;
    }

    private static void RecordPreviewUndo(RouletteTableRig rig)
    {
        Undo.RecordObject(rig, "Roulette Calibration Preview");
        Undo.RecordObject(rig.WheelTransform, "Roulette Calibration Preview Wheel Pose");
    }
}
