using UnityEngine;

public class AttackBehaviour : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private Animator animator;

    [SerializeField]
    private Equipment equipmentSystem;

    [SerializeField]
    private UIManager uiManager;

    [SerializeField]
    private PickupBehaviour pickupBehaviour;

    [Header("Configuration")]
    private bool isAttacking;

    [SerializeField]
    private float attackRange;

    [SerializeField]
    private LayerMask layerMask;

    [SerializeField]
    private Vector3 attackOffset;


    [SerializeField]
    private AudioSource attackAudio;

    void Update()
    {
        // Debug.DrawRay(transform.position + attackOffset, transform.forward * attackRange, Color.red);

        if (Input.GetMouseButtonDown(0) && CanAttack())
        {
            isAttacking = true;
            animator.SetTrigger("Attack");
            attackAudio.Play();
        }
    }

    void SendAttack()
    {
        Debug.Log("Attack sent");

        RaycastHit hit;

        if(Physics.Raycast(transform.position + attackOffset, transform.forward, out hit, attackRange, layerMask))
        {
            if(hit.transform.CompareTag("AI"))
            {
                EnemyAI enemy = hit.transform.GetComponent<EnemyAI>();
                enemy.TakeDammage(equipmentSystem.equipedWeaponItem.attackPoints);
            }
        }
    }

    bool CanAttack()
    {
        /* Pour attaquer on doit :
        - Avoir une arme �quip�e
        - Ne pas �tre en train d'attaquer
        - Ne pas avoir l'inventaire ouvert
        */
        return equipmentSystem.equipedWeaponItem != null && !isAttacking && !uiManager.atLeastOnePanelOpened && !pickupBehaviour.isBusy;
    }

    public void AttackFinished()
    {
        isAttacking = false;
    }
}