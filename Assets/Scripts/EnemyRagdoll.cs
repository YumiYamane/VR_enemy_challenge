using UnityEngine;
using UnityEngine.AI;

public class EnemyRagdoll : MonoBehaviour
{
    private Rigidbody[] ragdollBodies;
    private Collider[] ragdollColliders;

    private Animator animator;
    private Collider mainCollider;

    private bool isDead = false;

    void Awake()
    {
        animator = GetComponent<Animator>();
        mainCollider = transform.root.GetComponent<Collider>();

        ragdollBodies = GetComponentsInChildren<Rigidbody>();
        ragdollColliders = GetComponentsInChildren<Collider>();

        SetRagdoll(false);
    }

    void SetRagdoll(bool active)
    {
        foreach (Rigidbody rb in ragdollBodies)
        {
            rb.isKinematic = !active;
        }

        foreach (Collider col in ragdollColliders)
        {
            if (col != mainCollider)
                col.enabled = active;
        }
    }

    public void ActivateRagdoll()
    {
        if (isDead) return;

        isDead = true;

        if (mainCollider != null)
            mainCollider.enabled = false;

        if (animator != null)
            animator.enabled = false;

        SetRagdoll(true);
    }
}