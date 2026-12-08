using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int hitsToDie = 3;
    [SerializeField] private float deathAnimationLength = 3f;
    [SerializeField] private WordPuzzleManager puzzleManager;

    private int currentHits = 0;

    private Animator animator;
    private NavMeshAgent agent;
    private EnemyController enemyController;
    private EnemyRagdoll enemyRagdoll;

    private bool isDead = false;

    void Start()
    {
        animator = GetComponentInChildren<Animator>();
        agent = GetComponent<NavMeshAgent>();
        enemyController = GetComponent<EnemyController>();
        enemyRagdoll = GetComponentInChildren<EnemyRagdoll>();
    }

    public void TakeDamage()
    {
        if (isDead) return;

        currentHits++;

        Debug.Log("Enemy hit! " + currentHits + "/" + hitsToDie);

        if (currentHits >= hitsToDie)
        {
            StartCoroutine(Die());
        }
    }

    private IEnumerator Die()
    {
        isDead = true;

        if (agent != null)
        {
            agent.isStopped = true;
            agent.enabled = false;
        }

        if (enemyController != null)
            enemyController.enabled = false;

        if (animator != null)
            animator.SetTrigger("Death");

        yield return new WaitForSeconds(deathAnimationLength);

        if (enemyRagdoll != null)
            enemyRagdoll.ActivateRagdoll();
        
        puzzleManager.ShowInstructions();
        puzzleManager.ShowPuzzle();
    }
}