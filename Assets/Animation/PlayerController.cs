
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public Animator animator;       // Az Animator referencia
    public float walkSpeed = 2f;    // Séta sebesség
    public float runSpeed = 5f;     // Futás sebesség
    public float rotationSpeed = 700f; // Forgás sebesség (egérrel)

    private CharacterController controller; // A karakter mozgatásához
    private Camera mainCamera;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        mainCamera = Camera.main;
    }

    void Update()
    {
        // --- Egérrel forgatás ---
        float mouseX = Input.GetAxis("Mouse X");
        transform.Rotate(Vector3.up * mouseX * rotationSpeed * Time.deltaTime);

        // --- Mozgás ---
        float moveZ = 0f;
        bool isWalking = false;
        bool isRunning = false;

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        {
            moveZ = 1f;
            isWalking = true;
        }

        if (Input.GetKey(KeyCode.R))
        {
            isRunning = true;
        }

        // Sebesség kiválasztása
        float currentSpeed = isRunning ? runSpeed : (isWalking ? walkSpeed : 0f);

        // Elõre mozgás a karakter nézete szerint
        Vector3 move = transform.forward * currentSpeed * Time.deltaTime;
        controller.Move(move);

        // --- Animátor paraméterek ---
        animator.SetBool("JamesWalk", isWalking && !isRunning);
        animator.SetBool("JamesRun", isRunning);

        // Ugrás (Trigger)
        if (Input.GetKeyDown(KeyCode.Space))
        {
            animator.SetTrigger("JamesJump");
        }
    }
}
