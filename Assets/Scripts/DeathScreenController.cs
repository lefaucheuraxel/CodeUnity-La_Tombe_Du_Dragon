using UnityEngine;
using System.Collections;

public class DeathScreenController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float delayBeforeShow = 1.5f; // temps avant affichage (pendant l’anim du perso)

    private bool isShowing = false;


    public void Show()
    {
        if (isShowing) return; // évite de le relancer deux fois
        isShowing = true;

        gameObject.SetActive(true); // au cas où
        StartCoroutine(ShowCoroutine());
    }

    private IEnumerator ShowCoroutine()
    {
        yield return new WaitForSeconds(delayBeforeShow); // attends la fin de l’anim de mort du perso

        if (animator != null)
        {
            animator.Play("DeathScreenFadeIn");
        }
        else if (canvasGroup != null)
        {
            StartCoroutine(FadeIn());
        }
        else
        {
            Debug.LogError("Aucun Animator ni CanvasGroup trouvés sur le DeathScreen !");
        }
    }

    private IEnumerator FadeIn()
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0, 1, t);
            yield return null;
        }
        canvasGroup.alpha = 1;
    }
}
