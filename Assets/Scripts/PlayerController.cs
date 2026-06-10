using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Items")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private CharacterController charCon;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private InputActionReference lookAction;

    [Header("Camera Data")]
    [SerializeField] private Camera theCam;

    [Header("Locomotion Tuning")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float jumpForce;
    [SerializeField] private float minLookAngle;
    [SerializeField] private float maxLookAngle;
    [SerializeField] private float lookSpeed;

    [Header("Tracking object for NPC to track player")]
    [SerializeField] private Transform headTarget;

    [Header("Coin info")]
    [SerializeField] private int coinCnt = 0;

    [Header("Score")]
    [SerializeField] private TextMeshProUGUI scoreValue;

    [Header("Sound")]
    [SerializeField] private AudioClip dingSound;
    private AudioSource audioSource;

    private float ySpeed;
    private float horiRot;
    private float vertRot;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreValue.text = coinCnt.ToString();
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 lookInput = lookAction.action.ReadValue<Vector2>();

        // left/right 
        horiRot += lookInput.x * Time.deltaTime * lookSpeed;
        transform.rotation = Quaternion.Euler(0f, horiRot, 0f);

        // up/down
        vertRot -= lookInput.y * Time.deltaTime * lookSpeed;
        vertRot = Mathf.Clamp(vertRot, minLookAngle, maxLookAngle);
        theCam.transform.localRotation = Quaternion.Euler(vertRot, 0f, 0f);


        Vector2 moveInput = moveAction.action.ReadValue<Vector2>();

        Vector3 vertMove = transform.forward * moveInput.y;
        Vector3 horiMove = transform.right * moveInput.x;

        Vector3 moveAmount = horiMove + vertMove;
        moveAmount = moveAmount.normalized;
        moveAmount = moveAmount * moveSpeed;

        if (charCon.isGrounded)
        {
            ySpeed = 0f;

            if (jumpAction.action.WasPressedThisFrame())
            {
                ySpeed = jumpForce;
            }
        }

        ySpeed = ySpeed + (Physics.gravity.y * Time.deltaTime);

        moveAmount.y = ySpeed;
        charCon.Move(moveAmount * Time.deltaTime);

        UpdateNPCHeadPosition();


    }
    public void UpdateNPCHeadPosition()
    {
        headTarget.position = new Vector3(transform.position.x, 3.0f, transform.position.z);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check if the object we collided with is tagged as "Coin"
        if (other.CompareTag("Coin"))
        {
            if (audioSource != null && dingSound != null)
            {
                // PlayOneShot is best for sound effects as it prevents overlapping audio distortion
                audioSource.PlayOneShot(dingSound);
            }

            coinCnt++;
            scoreValue.text = coinCnt.ToString();
            Debug.Log("Collected Coin");
            Destroy(other.gameObject);
            GameManager.instance.SpawnRandomCoin();
        }
    }
}
