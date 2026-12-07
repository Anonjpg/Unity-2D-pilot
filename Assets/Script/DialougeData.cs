using UnityEngine;
using System;

[CreateAssetMenu(
    fileName = "New Dialogue",
    menuName = "Dialogue System/Dialogue Data"
)]
public class DialogueData : ScriptableObject
{
    [Serializable]
    public class DialogueLine
    {
        [Header("Dialogue")]
        public string speakerName;

        [TextArea(2, 5)]
        public string text;

        [Header("Camera")]
        public bool changeCamera;
        public float orthographicSize = 13.69f;
        public Vector3 cameraTargetOffset;

        [Header("Character Position")]
        public bool changePlayerPosition;
        public Vector3 playerPosition;

        public bool changeNPCPosition;
        public Vector3 npcPosition;
    }

    [Header("Dialogue Content")]
    public DialogueLine[] dialogueLines;
}