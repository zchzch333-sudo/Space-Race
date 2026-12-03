using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
public class PlayerBehavior : MonoBehaviour
{
    private InputAction upButton;
    private InputAction downButton;
    private InputAction leftButton;
    private InputAction rightButton;
    private Vector3 startPosition;
    private Vector3 screenPosition;
    private float moveSpeed = 4;
    public GameObject powerup;
    public GameObject player;
    public float powerupEaten;
    public GameManager gameManager;

    AudioSource MyCdPlayer;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        upButton = InputSystem.actions.FindAction("up");
        downButton = InputSystem.actions.FindAction("down"); 
        leftButton = InputSystem.actions.FindAction("left");
        rightButton = InputSystem.actions.FindAction("right");

        MyCdPlayer = GetComponent<AudioSource>();
        startPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
<<<<<<< Updated upstream
        Vector3 screenPosition = Camera.main.WorldToViewportPoint(transform.position);
        Vector3 playerPosition = transform.position;
=======
        transform.Rotate(0, Mouse.current.delta.ReadValue().x * 0.2f, 0);

>>>>>>> Stashed changes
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
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Powerup"))
        {
            moveSpeed += 6;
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
    public void ResetPlayer()
    {
        transform.position = startPosition;
        moveSpeed = 2;
        powerup.SetActive(true);
    }
<<<<<<< Updated upstream
=======
    void LateUpdate()
    {
        Camera.main.transform.position = transform.position + transform.rotation * new Vector3(0, 4, -7);
        Camera.main.transform.LookAt(transform.position);
    }
>>>>>>> Stashed changes
}
