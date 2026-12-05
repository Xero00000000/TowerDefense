using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float maxHealth;
    public float currentHealth;
    public float power;
    public int speed;

    public int currentPath = 52;

    [SerializeField] private FloatEventChannel _damageChannel;
    public Transform tF;

    public void Awake()
    {
        currentHealth = maxHealth;
        GameObject firstPath = FindObjectByInt(currentPath);
        transform.SetParent(firstPath.transform);
        transform.localPosition = Vector3.zero;
    }

    public void MoveOnGrid()
    {
        GameObject nextPath = FindObjectByInt(Mathf.Max(0, currentPath - speed));
        transform.SetParent(nextPath.transform);
        transform.localPosition = Vector3.zero;
        currentPath = Mathf.Max(0, currentPath - speed);
        if (currentPath == 0)
        {
            _damageChannel.Raise(this, power);
            Die();
        }
    }

    public GameObject FindObjectByInt(int targetValue)
    {
        Paths[] allObjects = FindObjectsByType<Paths>(FindObjectsSortMode.None);

        foreach (Paths obj in allObjects)
        {
            if (obj.pathOrder == targetValue)
            {
                return obj.gameObject;
            }
        }

        return null;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        Destroy(gameObject);
    }
}
