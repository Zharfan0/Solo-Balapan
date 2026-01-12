using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CannonBiru : MonoBehaviour
{
    public InputActionAsset InputActions;
    private InputAction moveAction;
    private InputAction fireAction;
    private InputAction specialAction;

    private Vector3 movementVector;
    public float moveSpeed = 5f;

    private Vector2 rotateVector;

    public GameObject peluruSpecial;
    public GameObject peluru;

    private bool isIsi = true;
    private float reloadTimer;

    public AudioClip shootClipMerah;
    public float shootVolume = 1f;

    private void OnEnable()
    {
        InputActions.FindActionMap("Player").Enable();
    }

    private void OnDisable()
    {
        InputActions.FindActionMap("Player").Disable();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction = InputActions.FindAction("Move");
        fireAction = InputActions.FindAction("Attack");
        specialAction = InputActions.FindAction("Attack2");

    }

    // Update is called once per frame
    void Update()
    {
        rotateVector = moveAction.ReadValue<Vector2>();
        reloadTimer -= Time.deltaTime;

        movementVector = moveAction.ReadValue<Vector2>();
        transform.Translate(Vector3.forward * movementVector.y * moveSpeed * Time.deltaTime, Space.Self);
        transform.Translate(Vector3.right * movementVector.x * moveSpeed * Time.deltaTime, Space.Self); ;

        if (fireAction.WasPressedThisFrame())
        {
            Instantiate(peluru, transform.position, transform.rotation);

            AudioManager.instance.PlaySFX(shootClipMerah, shootVolume);
        }

        if (specialAction.WasPressedThisFrame() && isIsi)
        {
            Instantiate(peluruSpecial, transform.position, transform.rotation);
            AudioManager.instance.PlaySFX(shootClipMerah, shootVolume);

            isIsi = false;

            reloadTimer = 2.0f;
        }

        if (reloadTimer < 0.0f)
        {
            isIsi = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Enemy")
        {
            SceneManager.LoadScene(3);
        }
    }
}
