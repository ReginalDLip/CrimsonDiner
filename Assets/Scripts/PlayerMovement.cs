using UnityEngine;

// Ini memaksa Unity untuk menambahkan CharacterController jika belum ada
[RequireComponent(typeof(CharacterController))] 
public class PlayerMovement : MonoBehaviour
{
    private CharacterController controller;
    private Vector3 playerVelocity;
    private bool isGrounded;

    [Header("Movement Settings")]
    public float speed = 6f;
    public float gravity = -9.81f; // Gravitasi bumi
    public float jumpHeight = 1.0f;

    void Start()
    {
        // 1. Mengambil komponen CharacterController yang ada di objek ini
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // 2. Cek apakah pemain menyentuh tanah
        isGrounded = controller.isGrounded;
        if (isGrounded && playerVelocity.y < 0)
        {
            playerVelocity.y = -2f; // Sedikit gaya ke bawah agar tetap menempel
        }

        // --- Gerakan WASD ---
        // 3. Ambil input dari keyboard
        float x = Input.GetAxis("Horizontal"); // Tombol A/D
        float z = Input.GetAxis("Vertical"); // Tombol W/S

        // 4. Tentukan arah gerakan berdasarkan ke mana pemain menghadap
        Vector3 move = transform.right * x + transform.forward * z;

        // 5. Terapkan gerakan
        controller.Move(move * speed * Time.deltaTime);

        // --- Lompat ---
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            // 6. Rumus fisika untuk lompatan
            playerVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // --- Gravitasi ---
        // 7. Terapkan gaya gravitasi
        playerVelocity.y += gravity * Time.deltaTime;
        // 8. Terapkan gerakan jatuh (gravitasi) ke controller
        controller.Move(playerVelocity * Time.deltaTime);
    }
    // FUNGSI BARU UNTUK MENDORONG OBJEK FISIKA
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Ambil Rigidbody dari objek yang kita tabrak
        Rigidbody body = hit.collider.attachedRigidbody;

        // Cek apakah objek itu punya Rigidbody dan BUKAN Kinematic
        if (body == null || body.isKinematic)
        {
            return;
        }

        // Jangan dorong benda jika kita menabraknya dari atas (misal, mendarat di atasnya)
        if (hit.moveDirection.y < -0.3f)
        {
            return;
        }

        // Hitung arah dorongan dari posisi kita
        Vector3 pushDir = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);

        // Beri gaya dorong ke Rigidbody
        body.AddForce(pushDir * speed, ForceMode.Impulse);
    }
}