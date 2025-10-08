using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class musuh : MonoBehaviour
{
    [SerializeField] Transform[] point;
    [SerializeField] Transform hero;
    Animator anim;
    Animator ladyAnim;

    int idxPoint = 0;
    int lastPoint = 0;
    float kec = 2f;

    bool isChasing = false;
    bool isAttacking = false;

    [SerializeField] float attackRange = 2f;
    [SerializeField] float attackCooldown = 2f;
    float lastAttackTime = 0f;

    void Start()
    {
        anim = GetComponent<Animator>();
        GameObject ladyPirate = GameObject.Find("Lady Pirate");
        ladyAnim = ladyPirate.GetComponent<Animator>();
    }

    void Update()
    {
        if (isAttacking)
        {
            AttackHero();
        }
        else if (isChasing)
        {
            float distance = Vector3.Distance(transform.position, hero.position);

            if (distance <= attackRange)
            {
                isAttacking = true;  // mulai mode attack
                anim.SetBool("isJalan", false);
            }
            else
            {
                ChaseHero();
            }
        }
        else
        {
            Patrol();
        }
    }

    void Patrol()
    {
        Vector3 posTarget = new Vector3(point[idxPoint].position.x, transform.position.y, point[idxPoint].position.z);
        transform.position = Vector3.MoveTowards(transform.position, posTarget, kec * Time.deltaTime);

        Vector3 dir = posTarget - transform.position;
        if (dir.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 10f * Time.deltaTime);

        if (Vector3.Distance(transform.position, posTarget) < 0.1f)
        {
            idxPoint++;
            if (idxPoint >= point.Length) idxPoint = 0;
            lastPoint = idxPoint;
        }

        anim.SetBool("isJalan", true);
    }

    void ChaseHero()
    {
        Vector3 targetPos = new Vector3(hero.position.x, transform.position.y, hero.position.z);
        transform.position = Vector3.MoveTowards(transform.position, targetPos, kec * Time.deltaTime);

        Vector3 dir = targetPos - transform.position;
        if (dir.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 10f * Time.deltaTime);

        anim.SetBool("isJalan", true);
    }

    void AttackHero()
    {
        anim.SetBool("isJalan", false);

        // Menghadap ke player
        Vector3 dir = hero.position - transform.position;
        dir.y = 0;
        if (dir.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 10f * Time.deltaTime);

        // Jalankan animasi serang tiap cooldown
        if (Time.time - lastAttackTime > attackCooldown)
        {
            anim.SetBool("isSerang", true);
            lastAttackTime = Time.time;
        }

        // Cek apakah player keluar jangkauan
        float distance = Vector3.Distance(transform.position, hero.position);
        if (distance > attackRange + 0.5f)  // sedikit toleransi
        {
            isAttacking = false;
            anim.SetBool("isSerang", false);
            anim.SetBool("isJalan", true);
        }
    }

    public void ResetAttack() // dari Animation Event
    {
        anim.SetBool("isSerang", false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isChasing = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isChasing = false;
            isAttacking = false;
            idxPoint = lastPoint;
        }
    }

    public void KenaHit()
    {        
        ladyAnim.SetBool("isHit", true);        
    }

    public void ResetHit()
    {
        ladyAnim.SetBool("isHit", false);
    }
}
