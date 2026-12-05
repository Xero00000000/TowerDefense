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
        Debug.Log("A");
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
        Debug.Log("B");
        List<Enemy> enemiesInRange = EnemiesInRange();

        foreach (Enemy enemy in enemiesInRange)
        {
            enemy.TakeDamage(damage);
            currentCooldown = cooldown;
            Debug.Log("C");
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
        Debug.Log("AA");
        List<Enemy> enemiesInRange = new List<Enemy>();

        Enemy[] allObjects = FindObjectsByType<Enemy>(FindObjectsSortMode.None);

        float maxDistanceSqr = radius * radius;

        foreach (Enemy obj in allObjects)
        {
            Debug.Log("BB");
            float distanceSqr = (obj.transform.position - transform.position).sqrMagnitude;
            if (distanceSqr <= maxDistanceSqr)
            {
                Debug.Log("CC");
                enemiesInRange.Add(obj);
            }
        }

        return enemiesInRange;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
