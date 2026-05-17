using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public enum PlayerState
{
    Normal,
    InDialogue,
    Paused
}

public class PlayerController : MonoBehaviour
{
    [Header("移动速度")]
    public float moveSpeed = 5f;

    public PlayerState currentState = PlayerState.Normal;

    private Rigidbody2D rb;
    private Vector2 moveInput;

    private IInteractable currentInteractable;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnInteract(InputValue value)
    {
        if (value.isPressed && currentInteractable != null)
        {
            currentInteractable.Interact();
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    void FixedUpdate()
    {
        if (currentState != PlayerState.Normal) return;

        rb.MovePosition(rb.position + moveSpeed * Time.deltaTime * moveInput);
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        IInteractable interactable = other.gameObject.GetComponent<IInteractable>();
        if (interactable != null)
        {
            currentInteractable = interactable;
            currentInteractable.GetPrompt();
        }
    }

    public void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.GetComponent<IInteractable>() == currentInteractable)
        {
            currentInteractable = null;
        }
    }

    public void SetState(PlayerState state)
    {
        currentState = state;
        if (currentState != PlayerState.Normal)
        {
            moveInput = Vector2.zero;
            rb.linearVelocity = Vector2.zero;
        }
    }
}
