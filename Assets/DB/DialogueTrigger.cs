using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DialogueCharacter
{
    public string name;
    public Sprite icon;
    public Vector2 imageSize = new Vector2(500, 500); // 👈 新增這行：每個角色圖片大小
    public Vector2 imagePosition = new Vector2(0, 0);   // 👈 控制圖片站位

    // 👇 新增這些屬性（名牌設定）
    public Sprite headerBackground;   // 名牌背景圖（可以是不同框框）
    public Color nameColor = Color.white;  // 角色名稱顏色
}

[System.Serializable]
public class DialogueLine
{
    public DialogueCharacter character;
    [TextArea(3, 10)]
    public string lineS;

    public bool hasChoices;          // 這句對話是否有選項
    public List<DialogueChoice> choices;     // 選項列表

    // ⭐ 新增：是否這句結束後切換場景
    public bool goToNextScene = false;

    // ⭐ 新增：要切換到哪個場景
    public string nextSceneName;

public Sprite teachingSprite;                 // 🖼️ 那一句對話的教學圖片（可空）
public bool showTeachingImage = false;        // 是否顯示教學圖片
public Vector2 teachingImageSize = new Vector2(400, 400); // 圖片大小
public Vector2 teachingImagePosition = new Vector2(600, 0); // 圖片座標


}

    [System.Serializable]
public class DialogueChoice
{
    public string choiceText;   // 選項文本
    public bool isCorrect;      // 是否正確
}

[System.Serializable]
public class Dialogue
{
    public List<DialogueLine> dialogueLines = new List<DialogueLine>();
}

public class DialogueTrigger : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Dialogue dialogue;

    void Start()
    {
        Triggerdialogue();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Triggerdialogue()
    {
        DialogueManager.Instance.startDialogue(dialogue);
    }

    /*
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            Triggerdialogue();
        }
    }
    */
}
