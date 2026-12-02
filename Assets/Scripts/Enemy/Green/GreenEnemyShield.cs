using UnityEngine;

public class GreenEnemyShield : MonoBehaviour
{
    private Enemy enemy;

    private void Awake()
    {
        enemy = GetComponentInParent<Enemy>();
    }

    // maybe change it so player attack has a bool called blocked and set that attack to blocked, now 1 attack can exit the trigger and still het the enemy
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player")) // Change player to player attack tag
            enemy.IsAttackBlocked = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) // Change player to player attack tag
            enemy.IsAttackBlocked = false;
    }

}
