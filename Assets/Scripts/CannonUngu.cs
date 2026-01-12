using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class CannonUngu : MonoBehaviour
{
    public InputActionAsset InputActions;
    private InputAction moveAction;
    private InputAction fireAction;
    private InputAction specialAction;

    //private Vector3 rotateVector;
    private Vector3 movementVector;
    public float moveSpeed = 5f;

    //private float rotateSpeed = 100.0f;

    public GameObject peluru;
    public GameObject peluruSpecial;

    private bool isIsi = true;
    private float reloadTimer;

    public AudioClip shootClipUngu;
    public float shootVolume = 1f;


    private Transform mainCamera;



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

        //// Offset posisi awal agar di atas platform
        //transform.position = new Vector3 (0, 1, 0);

        //// AMBIL MAIN CAMERA OTOMATIS
        //mainCamera = Camera.main.transform;
    }

    // Update is called once per frame
    void Update()
    {
        reloadTimer -= Time.deltaTime;

        movementVector = moveAction.ReadValue<Vector2>();
        transform.Translate(Vector3.forward * movementVector.y * moveSpeed * Time.deltaTime, Space.Self);
        transform.Translate(Vector3.right * movementVector.x * moveSpeed * Time.deltaTime, Space.Self);


        if (fireAction.WasPressedThisFrame() && isIsi)
        {
            Instantiate(peluru, transform.position, transform.rotation);
            Instantiate(peluru, transform.position, transform.rotation * Quaternion.Euler(0.0f, -10.0f, 0.0f));
            Instantiate(peluru, transform.position, transform.rotation * Quaternion.Euler(0.0f, 10.0f, 0.0f));

            isIsi = false;

            AudioManager.instance.PlaySFX(shootClipUngu, shootVolume);


            reloadTimer = 1.0f;
        }

        if (specialAction.WasPressedThisFrame() && isIsi)
        {
            Instantiate(peluruSpecial, transform.position, transform.rotation * Quaternion.Euler(0.0f, -2.0f, 0.0f));
            Instantiate(peluruSpecial, transform.position, transform.rotation * Quaternion.Euler(0.0f, 2.0f, 0.0f));

            AudioManager.instance.PlaySFX(shootClipUngu, shootVolume);

            isIsi = false;

            reloadTimer = 3.0f;
        }

        if (reloadTimer < 0.0f)
        {
            isIsi = true;
        }
    }

    // membuat game over
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Enemy")
        {
            SceneManager.LoadScene(3);
        }
    }


}