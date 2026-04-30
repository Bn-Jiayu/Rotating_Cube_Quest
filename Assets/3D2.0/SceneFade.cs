using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class SceneFade : MonoBehaviour
{
    public float fadeDuration = 1.0f;  // 淡出需要的秒數
    public Image fadeImage;
    public static SceneFade Instance;


    private void Awake()
{
    Instance = this;
    fadeImage.color = new Color(0, 0, 0, 0);
}


    public void FadeAndLoadScene(string sceneName)
    {
        StartCoroutine(FadeOut(sceneName));
    }

    private IEnumerator FadeOut(string sceneName)
    {
        float t = 0;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Clamp01(t / fadeDuration);

            fadeImage.color = new Color(0, 0, 0, alpha);
            yield return null;
        }

        // 淡出完成後切換場景
        SceneManager.LoadScene(sceneName);
    }
}
