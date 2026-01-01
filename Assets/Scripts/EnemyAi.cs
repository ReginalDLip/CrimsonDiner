using UnityEngine;
using UnityEngine.AI; // Wajib untuk NavMesh

public class EnemyAI : MonoBehaviour
{
    [Header("Status")]
    public float health = 3f;
    public bool isDead = false;

    [Header("Target")]
    public Transform player; // Kita akan isi ini otomatis

    [Header("Setting Serangan")]
    public float attackRange = 1.5f; // Jarak mulai menyerang
    public float timeBetweenAttacks = 2f; // Jeda antar serangan
    private float attackCooldown = 0f;

    // Komponen
    private NavMeshAgent agent;
    private Animator animator;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        
        // Otomatis cari player berdasarkan Tag "Player"
        // Pastikan objek Player Anda punya Tag "Player"!
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (isDead) return; // Kalau mati, diam saja

        // 1. Hitung jarak ke player
        float distance = Vector3.Distance(transform.position, player.position);

        // 2. Logika Pengejaran
        if (distance > attackRange)
        {
            // Kejar!
            agent.isStopped = false;
            agent.SetDestination(player.position);
            animator.SetBool("IsRunning", true); // Kirim sinyal lari ke Animator
        }
        else
        {
            // Sudah dekat, berhenti dan serang
            agent.isStopped = true;
            animator.SetBool("IsRunning", false); // Sinyal berhenti lari

            // Cek cooldown serangan
            if (attackCooldown <= 0)
            {
                Attack();
                attackCooldown = timeBetweenAttacks;
            }
        }

        // Kurangi cooldown
        if (attackCooldown > 0) attackCooldown -= Time.deltaTime;
    }

    void Attack()
    {
        // Hadapkan muka ke player
        transform.LookAt(player);
        // Mainkan animasi serang
        animator.SetTrigger("Attack");
        Debug.Log("Musuh Menyerang!");
        // Nanti di sini kita kurangi darah Player
    }

    // Fungsi ini dipanggil oleh PaluAttack.cs
    public void TakeDamage(float damageAmount)
    {
        if (isDead) return;

        health -= damageAmount;
        animator.SetTrigger("GetHit"); // Animasi kena pukul

        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;
        agent.enabled = false; // Matikan AI
        GetComponent<Collider>().enabled = false; // Matikan fisik (biar ga bisa dipukul lagi)
        animator.SetBool("IsDead", true); // Animasi mati
        
        // Hancurkan mayat setelah 10 detik (opsional)
        Destroy(gameObject, 10f);
    }
}