using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
	[Header("Movement")]
	public float moveSpeed = 5f;
	public float maxSpeed = 7f;
	public float groundDrag = 5f;

	[Header("Mouse Look")]
	public float mouseSensitivity = 100f;
	public Transform cameraTransform;

	[Header("Ground Check")]
	public float playerHeight = 1.8f;
	public LayerMask groundMask;

	private Rigidbody rb;
	private float xRotation;
	private bool grounded;

	void Start()
	{
		rb = GetComponent<Rigidbody>();
		rb.freezeRotation = true;

		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
	}

	void Update()
	{
		HandleMouseLook();
		GroundCheck();
		ControlDrag();
	}

	void FixedUpdate()
	{
		HandleMovement();
		LimitSpeed();
	}

	void HandleMovement()
	{
		float x = Input.GetAxisRaw("Horizontal");
		float z = Input.GetAxisRaw("Vertical");

		Vector3 moveDir = transform.forward * z + transform.right * x;
		rb.AddForce(moveDir.normalized * moveSpeed * 10f, ForceMode.Force);
	}

	void HandleMouseLook()
	{
		float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
		float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

		xRotation -= mouseY;
		xRotation = Mathf.Clamp(xRotation, -90f, 90f);

		cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
		transform.Rotate(Vector3.up * mouseX);
	}

	void GroundCheck()
	{
		grounded = Physics.Raycast(transform.position, Vector3.down, playerHeight / 2f + 0.2f, groundMask);
	}

	void ControlDrag()
	{
		rb.linearDamping = grounded ? groundDrag : 0f;
	}

	void LimitSpeed()
	{
		Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

		if (flatVel.magnitude > maxSpeed)
		{
			Vector3 limitedVel = flatVel.normalized * maxSpeed;
			rb.linearVelocity = new Vector3(limitedVel.x, rb.linearVelocity.y, limitedVel.z);
		}
	}
}
