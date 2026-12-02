using System.Collections.Generic;
using UnityEngine;

public class BlueBoss : MonoBehaviour
{
    public float TimeBetweenAttacks;
    float lastAttackTime = 0;
    public List<AttackButton> PossibleAttacks;
    AttackButton LastUsedButton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time >= lastAttackTime)
        {
            //add the current time to the button delay
            lastAttackTime = Time.time + TimeBetweenAttacks;
            StartRandomAttack();
               
        }
    }

    public void StartRandomAttack()
    {
        System.Random random = new();

        int r = random.Next(0, PossibleAttacks.Count);
        if (LastUsedButton != PossibleAttacks[r])
        {
            PossibleAttacks[r].Attack();
            //LastUsedButton = PossibleAttacks[r];
        }
    }

    public abstract class AttackButton : MonoBehaviour
    {
        public Transform[] spawnlocations;
        public GameObject[] Spawnables;
        public abstract void Spawn();
        public abstract void Attack();
    }

}

