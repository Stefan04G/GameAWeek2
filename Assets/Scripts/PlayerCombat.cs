using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    public int damage = 20;
    public float attackRange = 2f;
    public LayerMask enemyLayers;

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // Left mouse
        {
            Attack();
        }
    }

    void Attack()
    {
        Ray ray = new Ray(transform.position + Vector3.up, transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, attackRange, enemyLayers))
        {
            EnemyHealth enemy = hit.collider.GetComponent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
        }
    }
}
