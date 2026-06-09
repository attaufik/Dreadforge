using UnityEngine;
using UnityEngine.AI;

public class GolemAI : MonoBehaviour
{
    [Header("Target")]
    public Transform mechaTarget;

    [Header("Stats")]
    public float attackRange    = 15f;
    public float attackDamage   = 50f;
    public float attackCooldown = 2f;
    public float moveSpeed      = 2f;

    private NavMeshAgent agent;
    private Animator     anim;
    private float        lastAttackTime;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim  = GetComponent<Animator>();

        if (mechaTarget == null)
        {
            GameObject mecha = GameObject.FindWithTag("Mecha");
            if (mecha != null) mechaTarget = mecha.transform;
        }

        if (agent != null)
        {
            agent.speed           = moveSpeed;
            agent.stoppingDistance = attackRange - 2f;
            agent.radius          = 2f;
            agent.height          = 8f;
        }
    }

    void Update()
{
    if (mechaTarget == null || agent == null) return;

    float dist = Vector3.Distance(transform.position, mechaTarget.position);

    if (dist > attackRange)
    {
        // Kejar mecha
        agent.SetDestination(mechaTarget.position);
        agent.isStopped = false;
        if (anim != null) anim.SetFloat("Speed", agent.velocity.magnitude);
    }
    else
    {
        // Sudah dalam range — berhenti dan serang
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        if (anim != null) anim.SetFloat("Speed", 0f);

        // Hadap ke mecha
        Vector3 dir = (mechaTarget.position - transform.position).normalized;
        dir.y = 0;
        transform.rotation = Quaternion.Slerp(
            transform.rotation, 
            Quaternion.LookRotation(dir), 
            Time.deltaTime * 5f);

        if (Time.time - lastAttackTime > attackCooldown)
            Attack();
    }
}

void Attack()
{
    lastAttackTime = Time.time;
    if (anim != null) anim.SetTrigger("Attack");
    if (AudioManager.Instance != null) AudioManager.Instance.PlayGolemAttack();

    MechaController mc = mechaTarget.GetComponentInChildren<MechaController>();
    if (mc != null) mc.TakeDamage(attackDamage);

    Debug.Log("Golem menyerang! Damage: " + attackDamage);
}

    public void SetFrozen(bool frozen)
    {
        if (agent != null) agent.speed = frozen ? 0f : moveSpeed;
        if (anim  != null) anim.SetFloat("Speed", frozen ? 0f : 1f);
    }
}