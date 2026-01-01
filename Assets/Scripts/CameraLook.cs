using UnityEngine;

public class CameraLook : MonoBehaviour
{
    [Header("Mouse Settings")]
    public float mouseSensitivity = 5f;
    
    [Header("Object References")]
    public Transform playerBody; // Untuk memutar badan (Objek Player)
    public Transform playerCamera; // Untuk memutar kamera (Objek MainCamera)

    private float xRotation = 0f; // Variabel internal untuk rotasi atas/bawah

    void Start()
    {
        // Mengunci kursor di tengah layar dan menyembunyikannya
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // 1. Ambil input mouse
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // --- Rotasi Horizontal (Kiri/Kanan) ---
        // 2. Putar seluruh badan pemain (playerBody)
        playerBody.Rotate(Vector3.up * mouseX);

        // --- Rotasi Vertikal (Atas/Bawah) ---
        // 3. Hitung rotasinya (dibalik, jadi dikurangi)
        xRotation -= mouseY;
        
        // 4. Batasi rotasi agar tidak terbalik (dibatasi antara -90 dan 90 derajat)
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        // 5. Terapkan rotasi HANYA ke kamera (playerCamera)
        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }
}