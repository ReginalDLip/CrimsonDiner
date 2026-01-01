using UnityEngine;
using UnityEngine.InputSystem;

public class PaluAttack : MonoBehaviour
{
    private Animator animator;

    // --- TAMBAHKAN DUA VARIABEL INI ---
    public Transform playerCamera; // Slot untuk kamera, kita butuh ini
    public float attackRange = 1.5f; // Jarak ayunan palu
    public float attackRadius = 0.5f; // Lebar ayunan palu
    // ------------------------------------

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // Cek apakah mouse kiri baru saja ditekan
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            // 1. Kirim sinyal trigger ke Animator (untuk memainkan animasi)
            animator.SetTrigger("AttackTrigger");

            // 2. LANGSUNG lakukan pengecekan pukulan (hit)
            CheckHit();
        }
    }

    // Ini adalah fungsi yang kita panggil saat mouse diklik
    public void CheckHit()
    {
        Debug.Log("Pukulan Didaftarkan!"); // Cek di Console

        RaycastHit hit;
        
        // Tembakkan SphereCast (seperti Raycast tapi tebal) dari kamera
        if (Physics.SphereCast(playerCamera.position, attackRadius, playerCamera.forward, out hit, attackRange))
        {
            // Nanti kita akan cek tag "Enemy" di sini
            // if(hit.collider.CompareTag("Enemy"))
            // {
            //     Debug.Log("MEMUKUL: " + hit.collider.name);
            // }
            
            // Debugging: Lihat apa yang kita pukul
             Debug.Log("MEMUKUL: " + hit.collider.name);
        }
    }
}