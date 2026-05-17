using TMPro;
using UnityEngine;

public class DialogueUI : MonoBehaviour
{
    public static DialogueUI Instance;

    [Header("对话面板")]
    public GameObject dialoguePanel;

    [Header("对话文本")]
    public TMP_Text dialogueText;

    private void Awake()
    {
        Instance = this;
        dialoguePanel.SetActive(false);
    }

    public void ShowDialogue(string npcName, string content)
    {
        dialoguePanel.SetActive(true);
        dialogueText.text = npcName + "：\n" + content;
    }

    public void HideDialogue()
    {
        dialoguePanel.SetActive(false);
    }
}