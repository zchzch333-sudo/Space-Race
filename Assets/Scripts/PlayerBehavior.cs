using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
public class PlayerBehavior : MonoBehaviour
{
    private InputAction upButton;
    private InputAction downButton;
    private InputAction leftButton;
    private InputAction rightButton;
    private InputAction spaceButton;
    private InputAction pushButton;

    private Vector3 startPosition;
    private Vector3 screenPosition;
    private float moveSpeed = 4;
    public GameObject powerup;
    public GameObject player;
    public float powerupEaten;
    public GameManager gameManager;
    public float pushForce = 20;
    public float pushDistance = 2;
    public float pushRadius = 1.5f;
    public bool isJumped = false;

    AudioSource MyCdPlayer;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        upButton = InputSystem.actions.FindAction("up");
        downButton = InputSystem.actions.FindAction("down"); 
        leftButton = InputSystem.actions.FindAction("left");
        rightButton = InputSystem.actions.FindAction("right");
        spaceButton = InputSystem.actions.FindAction("jump");
        pushButton = InputSystem.actions.FindAction("push");
        isJumped = false;


        MyCdPlayer = GetComponent<AudioSource>();
        startPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, Mouse.current.delta.ReadValue().x * 0.5f, 0);

        if (gameManager.powerupEaten >= 5)
        {
            transform.localScale = Vector3.one * 2;
        }

        if (upButton.IsPressed())
        {
            transform.position += transform.forward * moveSpeed * Time.deltaTime;
        }

        if (downButton.IsPressed())
        {
            transform.position -= transform.forward * moveSpeed * Time.deltaTime;
        }

        if (leftButton.IsPressed())
        {
            transform.position -= transform.right * moveSpeed * Time.deltaTime;
        }

        if (rightButton.IsPressed())
        {
            transform.position += transform.right * moveSpeed * Time.deltaTime;
        }

        if (spaceButton.WasPressedThisFrame() && !isJumped)
        {
            GetComponent<Rigidbody>().AddForce(Vector3.up * 10, ForceMode.Impulse);
            isJumped = true;
        }
        if (pushButton.WasPressedThisFrame())
        {
            if (Physics.SphereCast(transform.position, 0.4f, transform.forward, out RaycastHit hit, pushDistance, ~0, QueryTriggerInteraction.Ignore))            {
                if (hit.rigidbody)
                {
                    hit.rigidbody.AddForce(transform.forward * pushForce, ForceMode.Impulse);
                }
            }
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Powerup"))
        {
            moveSpeed += 3;
            powerup = other.gameObject;
            gameManager.powerupEaten += 1;
            other.gameObject.SetActive(false);
        }
        else
        {
            MyCdPlayer.Play();
            transform.position = startPosition;
            Debug.Log("Touched");
            moveSpeed = 2;
            powerup.SetActive(true); 
        }
    }
    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Floor"))
        {
            isJumped = false;
        }

        if (other.gameObject.CompareTag("FallenDeath"))
        {
            ResetPlayer();
        }
    }
    
    public void ResetPlayer()
    {
        transform.position = startPosition;
        moveSpeed = 2;
        powerup.SetActive(true);
    }
    void LateUpdate()
    {
        Camera.main.transform.position = transform.position + transform.rotation * new Vector3(0, 4, -7);
        Camera.main.transform.LookAt(transform.position);
    }
}
