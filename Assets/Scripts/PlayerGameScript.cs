using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerGameScript : MonoBehaviour
{
    public InputActionAsset InputActions;
    private InputAction moveAction;
    private InputAction fireAction;

    private Vector2 rotateVector;

    private float rotateSpeed = 60.0f;

    public GameObject peluruMerah;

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
    }

    // Update is called once per frame
    void Update()
    {
        rotateVector = moveAction.ReadValue<Vector2>();

        transform.Rotate(Vector3.back * rotateVector.x * rotateSpeed * Time.deltaTime);

        if (fireAction.WasPressedThisFrame())
        {
            Instantiate(peluruMerah, transform.position, transform.rotation);
        }
    }
}
