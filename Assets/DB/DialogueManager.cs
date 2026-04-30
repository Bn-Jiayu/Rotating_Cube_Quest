using UnityEngine;
using UnityEngine.UI;  // UI元件要靠這個
using TMPro;
using System.Collections.Generic;
using System.Collections;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    public Image characterI;
    public TextMeshProUGUI characternameT;
    public TextMeshProUGUI dialogueareaT;
    public Image headerBackgroundI; // 名牌背景 Image

    public GameObject nextB;

    public Transform choicesPanel;       // 選項群組
    public GameObject choiceButtonPrefab; // 選項按鈕模板

    public Image teachingImage;

    private Queue<DialogueLine> lines;
    public bool isdialogueactiveB = false;
    public float typingSpeed = 0.06f;

public RectTransform dialoguePanel;   // 對話框最外層 RectTransform
public float enterDuration = 0.4f;    // 上升動畫時間
public float enterOffset = -400f;     // 從多下面開始（可調）
IEnumerator SlideInPanel()
{
    // 起始位置：往下偏移 enterOffset
    Vector3 startPos = dialoguePanel.localPosition + new Vector3(0, enterOffset, 0);
    Vector3 targetPos = dialoguePanel.localPosition;

    dialoguePanel.localPosition = startPos;

    float t = 0f;
    while (t < 1f)
    {
        t += Time.deltaTime / enterDuration;
        float smooth = Mathf.SmoothStep(0f, 1f, t);
        dialoguePanel.localPosition = Vector3.Lerp(startPos, targetPos, smooth);
        yield return null;
    }
}
private IEnumerator SlideOffAndLoadScene(string sceneName)
{
    Vector3 startPos = dialoguePanel.localPosition;
Vector3 targetPos = startPos + new Vector3(0, -Mathf.Abs(enterOffset), 0); // 往下滑

    float t = 0f;
    while (t < 1f)
    {
        t += Time.deltaTime / enterDuration;
        float smooth = Mathf.SmoothStep(0f, 1f, t);

        dialoguePanel.localPosition = Vector3.Lerp(startPos, targetPos, smooth);

        yield return null;
    }

    UnityEngine.SceneManagement.SceneManager.LoadScene("3D3");
}

    //public Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        lines = new Queue<DialogueLine>(); // 加上這行
    }

    public void startDialogue(Dialogue dialogue)
    {
        isdialogueactiveB = true;
        //animator.Play("show");

        // ⭐ 開場動畫：往上彈出
    StartCoroutine(SlideInPanel());

        lines.Clear();
        foreach (DialogueLine dialogueLine in dialogue.dialogueLines)
        {
            lines.Enqueue(dialogueLine);
        }

        Displaynextdialogueline();
    }

    private Coroutine typingCoroutine;

    public void Displaynextdialogueline()
    {
        // 收掉所有舊選項按鈕
        ClearChoices();

        if (lines.Count == 0)
        {
            Enddialogue();
            return;
        }

        DialogueLine currentline = lines.Dequeue();
        // ⭐ 若這一句被標記為切換場景句（在 Inspector 勾 goToNextScene）
    if (currentline.goToNextScene)
    {
        // 按下 next 時直接切換場景
        nextB.SetActive(true);

        // 換成點擊後換場景
        nextB.GetComponent<Button>().onClick.RemoveAllListeners();
        nextB.GetComponent<Button>().onClick.AddListener(() =>
        {
            // 開始協程：先滑出對話框，再換場景
    StartCoroutine(SlideOffAndLoadScene(currentline.nextSceneName));
        });
    }
    /*
    else
    {
        // ⭐ 正常流程：按 next = 下一句
        nextB.SetActive(true);
        nextB.GetComponent<Button>().onClick.RemoveAllListeners();
        nextB.GetComponent<Button>().onClick.AddListener(() =>
        {
            Displaynextdialogueline();
        });
    }*/

    // 🖼️ 教學圖片控制
if (currentline.showTeachingImage && currentline.teachingSprite != null)
{
    teachingImage.sprite = currentline.teachingSprite;
    teachingImage.gameObject.SetActive(true);

    // 調整大小
    teachingImage.rectTransform.sizeDelta = currentline.teachingImageSize;

    // 調整位置（AnchoredPosition）
    teachingImage.rectTransform.anchoredPosition = currentline.teachingImagePosition;
}
else
{
    teachingImage.gameObject.SetActive(false);
}


        characterI.sprite = currentline.character.icon;
        characterI.rectTransform.sizeDelta = currentline.character.imageSize;
        characterI.rectTransform.anchoredPosition = currentline.character.imagePosition; // 👈 新增這行
        characternameT.text = currentline.character.name;

        // 套用角色名牌設定
        if (headerBackgroundI != null && currentline.character.headerBackground != null)
        {
            headerBackgroundI.sprite = currentline.character.headerBackground;
        }

        characternameT.color = currentline.character.nameColor;

 // ✅ 只停止打字 Coroutine，避免干擾滑動動畫
    if (typingCoroutine != null)
        StopCoroutine(typingCoroutine);

    typingCoroutine = StartCoroutine(Typesentence(currentline));

    if (currentline.hasChoices)
        nextB.SetActive(false);
    else
        nextB.SetActive(true);

       /* // --- 如果有選項 ---
    if (currentline.hasChoices)
    {
        ShowChoices(currentline.choices);
        return; // 不要自動進下一句
    }
    */
    }

    void ShowChoices(List<DialogueChoice> choices)
{
    choicesPanel.gameObject.SetActive(true);

    foreach (DialogueChoice choice in choices)
    {
        GameObject buttonObj = Instantiate(choiceButtonPrefab, choicesPanel);
        TMP_Text buttonText = buttonObj.GetComponentInChildren<TMP_Text>();
        buttonText.text = choice.choiceText;

        Button btn = buttonObj.GetComponent<Button>();
        btn.onClick.AddListener(() =>
        {
            OnChoiceSelected(choice.isCorrect);
        });
    }
}

void OnChoiceSelected(bool isCorrect)
{
    ClearChoices();

    if (isCorrect)
    {
        Displaynextdialogueline();
    }
    else
    {
        // 重來
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            "3D2Scene"
        );
    }
}

void ClearChoices()
{
    choicesPanel.gameObject.SetActive(false);

    foreach (Transform child in choicesPanel)
    {
        Destroy(child.gameObject);
    }
}

    IEnumerator Typesentence(DialogueLine dialogueLine)
    {
        dialogueareaT.text = "";

        // ⭐ 在打字完成後才顯示選項
    if (dialogueLine.hasChoices)
    {
        ShowChoices(dialogueLine.choices);
    }

        foreach (char letter in dialogueLine.lineS.ToCharArray())
        {
            dialogueareaT.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

    }

    void Enddialogue()
    {
        isdialogueactiveB = false;
        //animator.Play("hide");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
