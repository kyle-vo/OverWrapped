using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;


namespace Supercyan.FreeSample
{
    public class SimpleSampleCharacterControl : MonoBehaviour
    {
        GameObject spawnedToy;
        public Transform playerHand;
        public float throwForce = 2.0f;
        public InputController.input input;     // Input type for the player
        public float dashSpeed = 8.0f;
        public int controllerId;

        // Add these new variables near your other throw-related variables
        [SerializeField] private Color minChargeColor = Color.yellow;
        [SerializeField] private Color maxChargeColor = Color.red;

        // Add new variables for charged throw
        [SerializeField] private float minThrowForce = 2.0f;
        [SerializeField] private float maxThrowForce = 10.0f;

        // Add this to the existing class members
        [SerializeField] private float throwChargeTime = 1.5f; // Time to reach max charge
        private float chargeStartTime;
        private float currentChargeForce;
        private bool isCharging = false;
        private Dictionary<InputController.playerActions, InputAction> _inputMap;   // needed so it can be reassigned when recompliling while running the game
        private Dictionary<InputController.playerActions, InputAction> inputMap     // Input map for the player
        {
            get
            {
                if (_inputMap == null)
                    _inputMap = InputController.getInputMap(input, controllerId);                  // Assings the inputMap from the input controller
                return _inputMap;
            }
            set
            {
                _inputMap = value;
            }
        }
        string horizontalTag;               // horizontal tagname
        string verticalTag;                 // vertical tagname
        bool controllerDetected = false;    // boolean for checking if a controller is detected

        [SerializeField] public float m_moveSpeed = 2;
        [SerializeField] private float m_turnSpeed = 200;
        [SerializeField] private float m_jumpForce = 4;

        [SerializeField] private Animator m_animator = null;
        [SerializeField] private Rigidbody m_rigidBody = null;
        private PlayerBoxUI playerBoxUI;

        private float m_currentV = 0;
        private float m_currentH = 0;
  

        private readonly float m_interpolation = 10;
        private readonly float m_walkScale = 0.33f;
        private readonly float m_backwardsWalkScale = 0.16f;
        private readonly float m_backwardRunScale = 0.66f;

        private bool m_wasGrounded;
        private Vector3 m_currentDirection = Vector3.zero;

        private float m_jumpTimeStamp = 0;
        private float m_minJumpInterval = 0.25f;
        private bool m_jumpInput = false;

        private float m_currentDashSpeed = 0;
        public float m_dash_acceleration = 8f;
        private float m_dashTimeStamp = 0;
        private float m_dashDuration = 1.5f;
        private float m_dashCooldown = 4f;
        private float m_dashCooldownStart = 0; 
        private bool m_dashInput = false;

        private bool m_isGrounded;

        [SerializeField] public Player player = null;
        private List<Collider> m_collisions = new List<Collider>();
        [SerializeField] public AudioManager audioManager;


        private void Awake()
        {
            if (!m_animator) { m_animator = gameObject.GetComponent<Animator>(); }
            if (!m_rigidBody) { m_rigidBody = gameObject.GetComponent<Rigidbody>(); } 

            player = new Player(transform.gameObject, playerHand);
            horizontalTag = InputController.getHorizontalTag(input, controllerId);
            verticalTag = InputController.getVerticalTag(input, controllerId);
            playerBoxUI = GetComponent<PlayerBoxUI>();
            m_dashCooldownStart = Time.time - m_dashCooldown;

            // If the input type is controller, it calls the function that checks if the controller is connected
            if (input == InputController.input.controller)
            {
                StartCoroutine("CheckForControllers");
                Debug.Log(controllerId);
                inputMap = InputController.getInputMap(input, controllerId);
            } 
        }

        public void setInput()
        {
            inputMap = InputController.getInputMap(input, controllerId);
        }


        // loops every second to check if a controller is connected or not
        IEnumerator CheckForControllers()
        {
            while (true)
            {
                yield return new WaitForSeconds(1f);
                // Ensure the controllerId is within bounds
                if (controllerId >= Input.GetJoystickNames().Length)
                {
                    Debug.LogWarning("Controller ID is out of range. No controller detected for this ID.");
                    continue;
                }

                // Get the controller name for the current ID
                string controller = Input.GetJoystickNames()[controllerId];
                Debug.Log("Controller name: " + controller);

                // Check if a valid controller name is detected
                bool validControllerDetected = !string.IsNullOrEmpty(controller);

                if (!controllerDetected && validControllerDetected)
                {
                    controllerDetected = true;
                    playerBoxUI.SetText("Controller was connected", "#FFFFFF");
                    if (inputMap == null) inputMap = InputController.getInputMap(input, controllerId);
                }
                else if (controllerDetected && !validControllerDetected)
                {
                    Debug.Log("Controller disconnected");
                    playerBoxUI.SetText("Controller was disconnected", "#FFCC00");
                    controllerDetected = false;
                }
            }
        }


        private void OnCollisionEnter(Collision collision)
        {
            ContactPoint[] contactPoints = collision.contacts;
            for (int i = 0; i < contactPoints.Length; i++)
            {
                if (Vector3.Dot(contactPoints[i].normal, Vector3.up) > 0.5f)
                {
                    if (!m_collisions.Contains(collision.collider))
                    {
                        m_collisions.Add(collision.collider);
                    }
                    m_isGrounded = true;
                }
            }
        }

        private void OnCollisionStay(Collision collision)
        {
            ContactPoint[] contactPoints = collision.contacts;
            bool validSurfaceNormal = false;
            for (int i = 0; i < contactPoints.Length; i++)
            {
                if (Vector3.Dot(contactPoints[i].normal, Vector3.up) > 0.5f)
                {
                    validSurfaceNormal = true; break;
                }
            }

            if (validSurfaceNormal)
            {
                m_isGrounded = true;
                if (!m_collisions.Contains(collision.collider))
                {
                    m_collisions.Add(collision.collider);
                }
            }
            else
            {
                if (m_collisions.Contains(collision.collider))
                {
                    m_collisions.Remove(collision.collider);
                }
                if (m_collisions.Count == 0) { m_isGrounded = false; }
            }
        }

        private void OnCollisionExit(Collision collision)
        {
            if (m_collisions.Contains(collision.collider))
            {
                m_collisions.Remove(collision.collider);
            }
            if (m_collisions.Count == 0) { m_isGrounded = false; } 
        }

        // This is done to add a delay when throwing so the animation makes sense
        // In the ThrowObject method:
        private void ThrowObject()
        {
            audioManager.PlayThrowSound();
            player.ThrowObject(playerBoxUI);
        }

        private void Update()
        {
            if (player != null && player.IsFrozen)
            {
                return;
            }

            if(inputMap == null)
            {
                return;
            }
     
            bool isHoldingToy = playerHand.childCount > 0;
            if (isHoldingToy)
            {
                if (inputMap[InputController.playerActions.throwToy].pressedThisFrame())
                {
                    isCharging = true;
                    chargeStartTime = Time.time;
                    currentChargeForce = minThrowForce;
                    playerBoxUI.SetText("Charging throw...", "#FFFF00");
                    m_animator.SetBool("IsCharging", true);
                }
                else if (inputMap[InputController.playerActions.throwToy].isPressed() && isCharging)
                {
                    float timeHeld = Time.time - chargeStartTime;
                    float chargeProgress = Mathf.Clamp01(timeHeld / throwChargeTime);
                    currentChargeForce = Mathf.Lerp(minThrowForce, maxThrowForce, chargeProgress);
                    
                    if (playerBoxUI != null)
                    {
                        float chargePercentage = chargeProgress;
                        playerBoxUI.SetSprintBar(chargePercentage);
                        playerBoxUI.OcillateSprintBar();
                        
                        string chargeText = $"Power: {(chargePercentage * 100):0}%";
                        Color lerpedColor = Color.Lerp(minChargeColor, maxChargeColor, chargePercentage);
                        string hexColor = UnityEngine.ColorUtility.ToHtmlStringRGB(lerpedColor);
                        playerBoxUI.SetText(chargeText, $"#{hexColor}");
                    }
                }
                else if (!inputMap[InputController.playerActions.throwToy].isPressed() && isCharging)
                {
                    isCharging = false;
                    m_animator.SetBool("IsCharging", false);
                    m_animator.SetTrigger("Throw");
                    player.throwForce = currentChargeForce;
                    Invoke("ThrowObject", .4f);
                    
                    if (playerBoxUI != null)
                    {
                        playerBoxUI.SetSprintBar(1f);
                        playerBoxUI.ResetSprintBarOpacity();
                        playerBoxUI.SetText("", "#FFFFFF");
                    }
                }
            }

            if (inputMap[InputController.playerActions.pickup].pressedThisFrame())
            {
                if (isHoldingToy)
                {
                    audioManager.PlayPlaceOnTableSound();
                    player.PlaceOnTable(playerBoxUI);
                }
                else
                {
                    audioManager.PlayPickupSound();
                    player.TryPickupToy(playerBoxUI);
                }
            }
            
            // Check for work input and try to work or wrap toy
            if (inputMap[InputController.playerActions.work].isPressed()) {
                GameObject toyOnTable = player.GetWorkingToy();
                if (!player.IsWorking() && toyOnTable == null)
                {
                    player.TryWorkOnItem();
                }
                if(!player.IsWorking() && toyOnTable == null)
                {
                    player.TryPaintItem();
                }
                if(!player.IsWorking() && toyOnTable == null)
                {
                    player.TryToWrapItem();
                }
                if (toyOnTable != null && toyOnTable.CompareTag("Toy"))
                {
                    player.WorkOnToy();
                }
                if (toyOnTable != null && toyOnTable.CompareTag("Paint"))
                {
                    player.PaintToy();
                }
                else if(toyOnTable != null && toyOnTable.CompareTag("Wrap"))
                {
                    player.WrapToy();
                }
            } 
            // Check if work input was released to stop working on or wrapping a toy
            else if(player.IsWorking() && !inputMap[InputController.playerActions.work].isPressed())
            {
                GameObject toyOnTable = player.GetWorkingToy();
                if (toyOnTable != null)
                {
                    Debug.Log("not pressing");
                    if (toyOnTable.CompareTag("Toy"))
                    {
                        player.StopWorking();
                    }
                    if (toyOnTable.CompareTag("Paint"))
                    {
                        player.StopPainting();
                    }
                    else if (toyOnTable.CompareTag("Wrap"))
                    {
                        player.StopWrapping();
                    }
                } 
            }

            if (inputMap[InputController.playerActions.jump].pressedThisFrame())
            {
                audioManager.PlayJumpSound();
                m_jumpInput = true;
            }

            if (inputMap[InputController.playerActions.drop].pressedThisFrame())
            {
                if (isHoldingToy)
                {
                    audioManager.PlayPlaceOnTableSound();
                    player.DropToy(playerBoxUI);
                }
            }

            if (inputMap[InputController.playerActions.dash].pressedThisFrame() && !m_dashInput && m_rigidBody.velocity.magnitude > .3f) 
            {
                if((Time.time - m_dashCooldownStart) >= m_dashCooldown) audioManager.PlayDashSound();
                m_dashInput = true;
                m_dashTimeStamp = Time.time;
            }
        }

        private void FixedUpdate()
        {
            if (player != null && player.IsFrozen)
            {
                m_animator.SetFloat("MoveSpeed", 0);
                return; // Skip all movement processing if frozen
            }
            m_animator.SetBool("Grounded", m_isGrounded);

            DirectUpdate();

            m_wasGrounded = m_isGrounded;
            m_jumpInput = false;
        }

        private void DirectUpdate()
        {
            float v = Input.GetAxis(verticalTag);
            float h = Input.GetAxis(horizontalTag);
            float playerSpeed = m_moveSpeed;
            Transform camera = Camera.main.transform;
            float dampTime = 0.1f;
            bool isTired = (Time.time - m_dashTimeStamp) >= m_dashDuration;
            bool dashCooldownOver = (Time.time - m_dashCooldownStart) >= m_dashCooldown;

            if (m_dashInput && !isTired && dashCooldownOver)
            {
                dampTime = 0.3f;
                m_currentDashSpeed += m_dash_acceleration * Time.deltaTime;
                m_currentDashSpeed = Mathf.Clamp(m_currentDashSpeed, m_moveSpeed, dashSpeed);
                playerSpeed = m_currentDashSpeed;
                playerBoxUI.SetSprintBar(1-(Time.time - m_dashTimeStamp) / m_dashDuration);
                playerBoxUI.OcillateSprintBar();
            }
            else if (m_dashInput && isTired)
            {
                m_currentDashSpeed = m_moveSpeed;
                m_dashCooldownStart = Time.time;
                m_dashInput = false;
                playerBoxUI.ResetSprintBarOpacity();
            }
            else if (!dashCooldownOver)
            {
                playerBoxUI.SetSprintBar((Time.time - m_dashCooldownStart) / m_dashCooldown);
                m_dashInput = false;
            }
            else
            {
               if(playerBoxUI != null) playerBoxUI.SetSprintBar(1f);
            }


            m_currentV = Mathf.Lerp(m_currentV, v, Time.deltaTime * m_interpolation);
            m_currentH = Mathf.Lerp(m_currentH, h, Time.deltaTime * m_interpolation);

            Vector3 direction = -Vector3.forward * m_currentV + camera.right * m_currentH;
            Vector3 currentVelocity = m_rigidBody.velocity; 


            if (direction.magnitude > 1f)
            {
                direction.Normalize(); // Ensures diagonal movement is the same speed as straight
            }

            if (direction != Vector3.zero)
            {
                m_currentDirection = Vector3.Slerp(m_currentDirection, direction, Time.deltaTime * m_interpolation);

                transform.rotation = Quaternion.LookRotation(m_currentDirection);
                currentVelocity.x = m_currentDirection.x * playerSpeed;
                currentVelocity.z = m_currentDirection.z * playerSpeed;
                m_rigidBody.velocity = currentVelocity;

                m_animator.SetFloat("MoveSpeed", direction.magnitude * (playerSpeed / m_moveSpeed), dampTime, Time.deltaTime);
            }

            JumpingAndLanding();
        }

        private void JumpingAndLanding()
        {
            bool jumpCooldownOver = (Time.time - m_jumpTimeStamp) >= m_minJumpInterval;

            Vector3 customGravity = Physics.gravity * 2f;
            m_rigidBody.AddForce(customGravity, ForceMode.Acceleration);

            if (jumpCooldownOver && m_isGrounded && m_jumpInput)
            {
                m_jumpTimeStamp = Time.time;
                m_rigidBody.AddForce(Vector3.up * m_jumpForce, ForceMode.Impulse);
            }
        }
    }
}