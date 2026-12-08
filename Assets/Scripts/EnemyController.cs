using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyController : MonoBehaviour
{
    public Transform player;
    public NavMeshAgent agent;
    
    public float attackDistance = 2f;
    public float rotationSpeed = 5f;
    public float attackCooldown = 1.5f;

    private EnemyAnimation enemyAnimation;
    private Coroutine attackCoroutine;

    void Start()
    {
        enemyAnimation = GetComponent<EnemyAnimation>();
    }
    
    void Update()
    {
        if (player == null) return;

        Vector3 playerPosition = player.position;
        Vector3 enemyPosition = transform.position;

        playerPosition.y = 0;
        enemyPosition.y = 0;

        float distance = Vector3.Distance(enemyPosition, playerPosition);

        
        if (distance <= attackDistance)
        {
            agent.isStopped = true;
            agent.updateRotation = false;

            RotateTowardsPlayer();

            if (attackCoroutine == null)
                attackCoroutine = StartCoroutine(AttackRepeatedly());
        }
        else
        {
            if (attackCoroutine != null)
            {
                StopCoroutine(attackCoroutine);
                attackCoroutine = null;
            }
            
            agent.SetDestination(player.position);

            if (!agent.pathPending &&
                agent.hasPath &&
                agent.remainingDistance <= agent.stoppingDistance + 0.1f)
            {
                agent.isStopped = true;
                agent.updateRotation = false;

                RotateTowardsPlayer();
            }
            else
            {
                agent.isStopped = false;
                agent.updateRotation = true;
            }
        }
    }

    void RotateTowardsPlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }
    }

    IEnumerator AttackRepeatedly()
    {
        while (true)
        {
            enemyAnimation.PlayAttack();

            yield return new WaitForSeconds(attackCooldown);

            if (player == null) break;

            Vector3 p = player.position;
            Vector3 e = transform.position;

            p.y = 0;
            e.y = 0;

            float distance = Vector3.Distance(e, p);

            if (distance > attackDistance) break;
        }

        attackCoroutine = null;
    }
}
