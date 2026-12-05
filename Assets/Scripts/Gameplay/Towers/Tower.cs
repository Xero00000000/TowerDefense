using UnityEngine;
using System.Collections.Generic;

public class Tower : MonoBehaviour
{
    [SerializeField] private float radius = 5f;
    [SerializeField] private float damage = 5f;

    [SerializeField] private int cooldown = 0;
    private int currentCooldown = 0;
    [SerializeField] private bool targetting;

    public void ActTurn(object a)
    {
        if (currentCooldown == 0)
        {
            if (!targetting)
            {
                DealAreaDamage();
            }
            else
            {
                DealTargetDamage();
            }
        }
        else
        {
            currentCooldown -= 1;
        }
    }

    private void DealAreaDamage()
    {
        List<Enemy> enemiesInRange = EnemiesInRange();

        foreach (Enemy enemy in enemiesInRange)
        {
            enemy.TakeDamage(damage);
            currentCooldown = cooldown;
        }
    }

    private void DealTargetDamage()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, radius);

        foreach (Collider hit in hitColliders)
        {
            if (hit.TryGetComponent(out Enemy enemy))
            {
                enemy.TakeDamage(damage);
                currentCooldown = cooldown;
                break;
            }
        }
    }

    public List<Enemy> EnemiesInRange()
    {
        List<Enemy> enemiesInRange = new List<Enemy>();
        Enemy[] allObjects = FindObjectsByType<Enemy>(FindObjectsSortMode.None);

        float maxDistanceSqr = radius * radius;
        Vector2 towerPos2D = transform.position;

        foreach (Enemy obj in allObjects)
        {
            Vector2 enemyPos2D = GetEnemyPosition2D(obj);

            float distanceSqr = (enemyPos2D - towerPos2D).sqrMagnitude;
            if (distanceSqr <= maxDistanceSqr)
            {
                enemiesInRange.Add(obj);
            }
        }

        return enemiesInRange;
    }

    private Vector2 GetEnemyPosition2D(Enemy enemy)
    {
        Collider2D col2D = enemy.GetComponentInChildren<Collider2D>();
        if (col2D != null) return col2D.bounds.center;

        Renderer rend = enemy.GetComponentInChildren<Renderer>();
        if (rend != null) return rend.bounds.center;

        RectTransform[] rects = enemy.GetComponentsInChildren<RectTransform>();
        if (rects.Length > 1) return rects[1].position;

        return enemy.transform.position;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
