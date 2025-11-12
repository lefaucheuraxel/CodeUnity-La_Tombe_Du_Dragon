using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class SceneTransition : MonoBehaviour
{
    public static SceneTransition Instance;

    [Header("Fade Panel")]
    [SerializeField] private GameObject fadePanel; // GameObject parent du fade
    [SerializeField] private Image fadeImage;
    [SerializeField] private float fadeDuration = 1f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (fadePanel != null)
                DontDestroyOnLoad(fadePanel);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void LoadScene(string sceneName)
    {
        StartCoroutine(LoadSceneRoutine(sceneName));
    }

    private IEnumerator LoadSceneRoutine(string sceneName)
    {
        // S'assure que le panel est actif
        if (fadePanel != null)
            fadePanel.SetActive(true);

        // FADE OUT
        if (fadeImage != null)
            yield return StartCoroutine(Fade(1));

        // Charger la nouvelle scène
        yield return SceneManager.LoadSceneAsync(sceneName);

        // Après le chargement, le fadePanel et fadeImage existent toujours (persistants)

        // FADE IN
        if (fadeImage != null)
            yield return StartCoroutine(Fade(0));

        // Désactive le panel si nécessaire
        if (fadePanel != null)
            fadePanel.SetActive(false);
    }

    private IEnumerator Fade(float targetAlpha)
    {
        if (fadeImage == null) yield break;

        float startAlpha = fadeImage.color.a;
        float time = 0;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            float alpha = Mathf.Lerp(startAlpha, targetAlpha, time / fadeDuration);
            fadeImage.color = new Color(0, 0, 0, alpha);
            yield return null;
        }

        fadeImage.color = new Color(0, 0, 0, targetAlpha);
    }
}
