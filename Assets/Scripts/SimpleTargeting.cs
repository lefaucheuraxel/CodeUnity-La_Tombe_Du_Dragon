using UnityEngine;

public class SimpleTargeting : MonoBehaviour
{
    [Header("Targeting Settings")]
    [SerializeField]
    private float maxTargetDistance = 10f;
    
    [SerializeField]
    private LayerMask enemyLayerMask;
    
    [Header("Visual Feedback")]
    [SerializeField]
    private GameObject targetIndicator; // Un simple GameObject à activer/désactiver
    
    private Transform currentTarget;
    
    public Transform CurrentTarget => currentTarget;
    public bool HasTarget => currentTarget != null;
    
    void Update()
    {
        // Touche A pour lock/unlock
        if (Input.GetKeyDown(KeyCode.A))
        {
            if (HasTarget)
            {
                UnlockTarget();
            }
            else
            {
                LockNearestTarget();
            }
        }
        
        // Vérifier si la cible est toujours valide
        if (HasTarget && !IsValidTarget(currentTarget))
        {
            UnlockTarget();
        }
        
        // Mettre à jour l'indicateur visuel
        UpdateTargetIndicator();
    }
    
    void LockNearestTarget()
    {
        Transform nearestEnemy = FindNearestEnemy();
        if (nearestEnemy != null)
        {
            currentTarget = nearestEnemy;
            Debug.Log($"Cible verrouillée: {currentTarget.name}");
        }
        else
        {
            Debug.Log("Aucun ennemi à portée - Vérifiez le LayerMask et la distance");
        }
    }
    
    void UnlockTarget()
    {
        if (HasTarget)
        {
            Debug.Log($"Cible déverrouillée: {currentTarget.name}");
        }
        currentTarget = null;
    }
    
    Transform FindNearestEnemy()
    {
        // Méthode 1: Avec LayerMask (si configuré)
        if (enemyLayerMask.value != 0)
        {
            Collider[] enemies = Physics.OverlapSphere(transform.position, maxTargetDistance, enemyLayerMask);
            Debug.Log($"Ennemis trouvés avec LayerMask: {enemies.Length}");
            
            Transform nearest = null;
            float nearestDistance = float.MaxValue;
            
            foreach (Collider enemy in enemies)
            {
                if (IsValidTarget(enemy.transform))
                {
                    float distance = Vector3.Distance(transform.position, enemy.transform.position);
                    if (distance < nearestDistance)
                    {
                        nearestDistance = distance;
                        nearest = enemy.transform;
                    }
                }
            }
            
            if (nearest != null) return nearest;
        }
        
        // Méthode 2: Recherche par tag "AI" (fallback)
        GameObject[] allEnemies = GameObject.FindGameObjectsWithTag("AI");
        Debug.Log($"Ennemis trouvés avec tag AI: {allEnemies.Length}");
        
        Transform nearest2 = null;
        float nearestDistance2 = float.MaxValue;
        
        foreach (GameObject enemy in allEnemies)
        {
            if (IsValidTarget(enemy.transform))
            {
                float distance = Vector3.Distance(transform.position, enemy.transform.position);
                Debug.Log($"Ennemi {enemy.name} à distance: {distance:F2}");
                
                if (distance < nearestDistance2)
                {
                    nearestDistance2 = distance;
                    nearest2 = enemy.transform;
                }
            }
        }
        
        return nearest2;
    }
    
    bool IsValidTarget(Transform target)
    {
        if (target == null) return false;
        
        // Vérifier si c'est un ennemi
        EnemyAI enemyAI = target.GetComponent<EnemyAI>();
        if (enemyAI == null) 
        {
            Debug.Log($"{target.name} n'a pas de composant EnemyAI");
            return false;
        }
        
        // Vérifier la distance
        float distance = Vector3.Distance(transform.position, target.position);
        if (distance > maxTargetDistance) 
        {
            Debug.Log($"{target.name} trop loin: {distance:F2} > {maxTargetDistance}");
            return false;
        }
        
        Debug.Log($"{target.name} est une cible valide à {distance:F2}m");
        return true;
    }
    
    void UpdateTargetIndicator()
    {
        if (targetIndicator != null)
        {
            if (HasTarget)
            {
                targetIndicator.SetActive(true);
                // Positionner l'indicateur au-dessus de la cible
                Vector3 targetPos = currentTarget.position + Vector3.up * 2f;
                targetIndicator.transform.position = targetPos;
            }
            else
            {
                targetIndicator.SetActive(false);
            }
        }
    }
    
    // Méthode pour obtenir la direction vers la cible (pour AttackBehaviour)
    public Vector3 GetDirectionToTarget()
    {
        if (!HasTarget) return transform.forward;
        
        Vector3 direction = (currentTarget.position - transform.position).normalized;
        direction.y = 0; // Garder seulement la direction horizontale
        return direction;
    }
    
    void OnDrawGizmos()
    {
        // Dessiner la portée de ciblage
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, maxTargetDistance);
        
        // Dessiner la ligne vers la cible
        if (HasTarget)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, currentTarget.position);
        }
    }
}
