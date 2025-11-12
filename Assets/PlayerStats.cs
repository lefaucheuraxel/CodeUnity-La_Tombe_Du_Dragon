using UnityEngine;
using UnityEngine.UI;

public class PlayerStats : MonoBehaviour
{
    [Header("Other elements references")]
    [SerializeField]
    private Animator animator;

    [SerializeField]
    private MoveBehaviour playerMovementScript;

    [Header("Health")]

    [SerializeField]
    private float currentHealth;

    [SerializeField]
    private float maxHealth = 100f;

    [SerializeField]
    private Image healthBarFill;

    public float currentArmorPoints;

    [HideInInspector]
    public bool isDead = false;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    void Update()
    {
        if (Input.GetKeyUp(KeyCode.K))
        {
            TakeDamage(15f);
        }
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= (damage * (1 - (currentArmorPoints / 100)));
        if (currentHealth < 0 && !isDead)
        {
            Die();
        }

        UpdateHealthBarFill();
    }

    private void Die()
    {
        Debug.Log("PLAYER DIED");
        isDead = true;
        playerMovementScript.canMove = false;
        animator.SetTrigger("Die");
    }
    public void OnDeathAnimationEnd()
    {
        FindObjectOfType<UIManager>().ShowDeathScreen();
    }

    void UpdateHealthBarFill()
    {
        healthBarFill.fillAmount = currentHealth / maxHealth;
    }
}
