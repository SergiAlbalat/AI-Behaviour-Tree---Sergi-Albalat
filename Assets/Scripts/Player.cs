using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(CharacterController))]

public class Player : MonoBehaviour, IHurtable, InputSystem_Actions.IPlayerActions
{
    private CharacterController _characterController;
    private InputSystem_Actions _inputSystemActions;
    private Vector3 _movement = Vector3.zero;
    [SerializeField] private float speed = 5f;
    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        _inputSystemActions = new InputSystem_Actions();
        _inputSystemActions.Player.SetCallbacks(this);
    }
    private void OnEnable()
    {
        _inputSystemActions.Enable();
    }
    private void OnDisable()
    {
        _inputSystemActions.Disable();
    }
    public void OnHurt()
    {
        Debug.Log("Player got hurt");
    }
    public void OnMove(InputAction.CallbackContext context)
    {
        _movement = new Vector3(context.ReadValue<Vector2>().x, 0, context.ReadValue<Vector2>().y) * Time.deltaTime * speed;
    }
    private void FixedUpdate()
    {
        _characterController.Move(_movement);
    }
}
