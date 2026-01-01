using UnityEngine;
using UnityEngine.InputSystem;
using TMPro; // Wajib untuk mengakses TextMeshPro
using Unity.VisualScripting; // Wajib untuk akses Visual Scripting
public class PlayerInteract : MonoBehaviour
{
    [Header("References")]
    public Transform playerCamera;
    public GameObject interactUI; // Slot untuk teks UI kita
    public TextMeshProUGUI interactText; // (Opsional) Jika ingin ubah kata-kata via kode

    [Header("Settings")]
    public float interactDistance = 3f;

    void Update()
    {
        RaycastHit hit;
        // Tembakkan laser
        bool isHitting = Physics.Raycast(playerCamera.position, playerCamera.forward, out hit, interactDistance);

        // Cek: Apakah kena sesuatu? DAN Apakah yang kena itu punya Tag "Interactable"?
        if (isHitting && hit.collider.CompareTag("Interactable"))
        {
            // Nyalakan Teks UI
            interactUI.SetActive(true);

            // --- INI BAGIAN YANG BARU ---
            // Cek Input [E]
            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                // Debugging: Cetak pesan ke Console untuk memastikan tombol E bekerja
                Debug.Log("Tombol E Ditekan! Mengirim sinyal ke: " + hit.collider.name); 
                
                // Kirim sinyal ke Visual Script
                CustomEvent.Trigger(hit.collider.gameObject, "Interact");
            }
            // ---------------------------
        }
        else
        {
            // Jika tidak kena apa-apa: MATIKAN Teks UI
            interactUI.SetActive(false);
        }
    }
}