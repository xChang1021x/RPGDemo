using UnityEngine;

public class NPCInteractable : MonoBehaviour, IInteractable
{
    [Header("NPC名字")]
    public string npcName = "老人";

    [Header("对话内容")]
    public string dialogueText = "你好，冒险者，欢迎来到这个世界。";

    [Header("对话选项")]
    public string dialogueOptions = "点击 E 交互";

    private bool isTalking;

    public void Interact()
    {
        PlayerController pc = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        if (!isTalking)
        {
            pc.SetState(PlayerState.InDialogue);
            DialogueUI.Instance.ShowDialogue(npcName, dialogueText);
            isTalking = true;
        }
        else
        {
            pc.SetState(PlayerState.Normal);
            DialogueUI.Instance.HideDialogue();
            isTalking = false;
        }
    }

    public void GetPrompt()
    {
        Debug.Log(npcName + " " + dialogueOptions);
    }
}
