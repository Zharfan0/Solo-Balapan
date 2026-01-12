using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using static CannonType;

public class PlayerSelectionScript : MonoBehaviour
{
    public InputActionAsset InputActions;
    private InputAction moveAction;

    private Vector2 movementVector;

    private float speed = 2.0f;

    public TMP_Text namaText;
    public TMP_Text cannonText;

    private Renderer playerRenderer;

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
        //Memunculkan nama di selection
        namaText.text = "Nama = " + SaveData.instance.nama;

        cannonText.text = "Cannon = ";

        moveAction = InputActions.FindAction("Move");

        //agar player berubah sesuai dengan pilihan
        playerRenderer = GetComponent<Renderer>();

    }

    // Update is called once per frame
    void Update()
    {
        movementVector = moveAction.ReadValue<Vector2>();

        transform.Translate(Vector2.right * movementVector.x * speed * Time.deltaTime);
        transform.Translate(Vector2.up * movementVector.y * speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Biru"))
        {
            cannonText.text = "Cannon = Biru";
            SaveData.instance.selectedCannon = CannonType.Biru;
            playerRenderer.material.color = Color.blue;
        }

        if (other.CompareTag("Hijau"))
        {
            cannonText.text = "Cannon = Hijau";
            SaveData.instance.selectedCannon = CannonType.Hijau;
            playerRenderer.material.color = Color.green;
        }

        if (other.CompareTag("Ungu"))
        {
            cannonText.text = "Cannon = Ungu";
            SaveData.instance.selectedCannon = CannonType.Ungu;
            playerRenderer.material.color = new Color(0.5f, 0f, 0.5f);
        }

        if (other.CompareTag("Exit"))
        {
            SceneManager.LoadScene(2);
        }
    }



}
