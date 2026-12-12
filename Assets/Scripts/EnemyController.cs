using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    public Transform player;
    public ParticleSystem muzzleFlash;
    public AudioSource gunAudio;
    
    [Header("Healing Audio")]
    public AudioSource healAudio; // Drag a new AudioSource here
    public AudioClip healSound;   // Drag your heal sound here

    private NavMeshAgent agent;
    private Animator animator;
    private EnemyHealth health;

    public float enemySpeed = 9f; 

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        health = GetComponent<EnemyHealth>();
        agent.speed = enemySpeed; 
    }

    public void MoveToPlayer()
    {
        agent.isStopped = false;
        agent.SetDestination(player.position);
        animator.SetFloat("Speed", agent.velocity.magnitude);
    }

    public void StopMoving()
    {
        agent.isStopped = true;
        animator.SetFloat("Speed", 0);
    }

    public void Dodge()
    {
        agent.isStopped = false;
        Vector3 dodgeTarget = transform.position - transform.forward * 5f;
        agent.SetDestination(dodgeTarget);
        animator.SetFloat("Speed", agent.velocity.magnitude);
    }

    public void Heal()
    {
        StopMoving();
        
        // Only play sound if the heal was actually successful
        bool wasSuccessful = health.Heal(30f);
        
        if (wasSuccessful && healAudio != null && healSound != null)
        {
            healAudio.PlayOneShot(healSound);
        }
    }

    public void Shoot()
    {
        StopMoving();
        animator.SetTrigger("Shoot");
        
        if (muzzleFlash != null) muzzleFlash.Play();
        if (gunAudio != null) gunAudio.PlayOneShot(gunAudio.clip);

        Vector3 rayOrigin = transform.position + (Vector3.up * 1f); 
        Vector3 targetPoint = player.position + (Vector3.up * 1f); 
        Vector3 direction = (targetPoint - rayOrigin).normalized;

        RaycastHit hit;
        if (Physics.SphereCast(rayOrigin, 0.2f, direction, out hit, 50f))
        {
            if (hit.transform.root == this.transform.root) return;

            PlayerHealthAndShooting playerHealth = hit.transform.GetComponentInParent<PlayerHealthAndShooting>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(10f);
                GetComponent<EnemyAI>().ReceiveReward(10f); 
            }
        }
    }
}