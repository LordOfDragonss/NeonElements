using UnityEngine;

public class GunButtonAttack : BlueBoss.AttackButton
{
    public override void Attack()
    {
        Debug.Log("Gun Attack Go");
        Spawn();
    }

    public override void Spawn()
    {
        foreach(Transform l in spawnlocations)
        {
            Instantiate(Spawnables[0], l.position, l.rotation, transform);
        }
    }
}
