using UnityEngine;

public class Portal : MonoBehaviour
{
    public string nextSceneName;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SceneTransition.Instance.LoadScene(nextSceneName);
        }
    }
}
