using DG.Tweening.Plugins.Options;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControllerScript : MonoBehaviour
{
    [SerializeField] Rigidbody rigidBody;

    [SerializeField] float baseSwimSpeed;
    [SerializeField] float fastSwimSpeed;

    private float stamina;
    [SerializeField] float staminaRegenRate = 5f;
    [SerializeField] float fastSwimStaminaDecreaseRate = 5f;
    private bool isFastSwimming = false;
    private TrailRenderer trailRenderer;

    private bool isFacingRight = true;

    private bool inWater = true;
    private Vector3 Gravity;
    public float weight = 0f;
    [SerializeField] StaminaBarScript staminaBarScript;

    private PlayerState player_state;

    void Awake()
    {
        player_state = this.gameObject.GetComponent<PlayerState>();
    }

    private void Start()
    {
        trailRenderer = gameObject.GetComponent<TrailRenderer>();
    }

/*    private void Update() //Moved to fixed update for fixing z drift testing
    {
        Swimming();
        Weight();
        stamina = staminaBarScript.GetStamina();
    }*/

    private void FixedUpdate()
    {
        Swimming();
        Weight();
        stamina = staminaBarScript.GetStamina();

        transform.position = new Vector3(transform.position.x, transform.position.y, 0f); //PUT HERE TO STOP BUG PLEASE FIX
    }

    private void Swimming()
    {
        //Gets positions for movement

        Vector3 mouseScreenPos = Mouse.current.position.ReadValue();

        Vector3 currentPOS = transform.position;

        Vector3 mousePOS = mouseScreenPos;
        mousePOS.z = -Camera.main.transform.position.z;
        mousePOS = Camera.main.ScreenToWorldPoint(mousePOS);
        mousePOS.z = 0;

        //Look towards Cursor segment

        Vector3 direction = mousePOS - currentPOS;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        if ((direction.x < 0 && isFacingRight) || (direction.x > 0 && !isFacingRight)) //Handles sprite flipping
        {
            FlipSprite();
        }

        transform.rotation = Quaternion.Euler(0, 0, angle - 90f); //Look towards cursor

        if (Mouse.current != null && Mouse.current.leftButton.isPressed && inWater)
        {
            isFastSwimming = Input.GetKey(KeyCode.Space) && stamina > 0;
            float speed = isFastSwimming ? (fastSwimSpeed + GameManager.instance.FastSwimSpeedLevel * 7f - weight): (baseSwimSpeed + GameManager.instance.BaseSwimSpeedLevel * 5f - weight);

            //Move towards Cursor
            if (Vector3.Distance(currentPOS, mousePOS) > 1f)
            {
                if (isFastSwimming)
                {
                    staminaBarScript.DecreaseStamina.Invoke(fastSwimStaminaDecreaseRate * Time.deltaTime);
                    trailRenderer.emitting = true;
                }
                else
                {
                    staminaBarScript.IncreaseStamina.Invoke(staminaRegenRate/2 * Time.deltaTime); //Regular swimming regens 50% of stamina regen rate
                    trailRenderer.emitting = false;
                }

                rigidBody.linearVelocity = direction.normalized * speed + Gravity;
            }
        }
        else
        {
            isFastSwimming = false;
            staminaBarScript.IncreaseStamina.Invoke(staminaRegenRate * Time.deltaTime); //Increases stamina by 5 when staying still
            rigidBody.linearVelocity = Vector3.Lerp(rigidBody.linearVelocity, Vector3.zero, 3 * Time.deltaTime); //Slows movement to 0;

            rigidBody.AddForce(Gravity, ForceMode.Acceleration);
        }
    }

    private void Weight()
    {
        float gravityPower = 0.5f;

        if (weight < 0)
        {
            weight = 0;
        }

        if (!inWater)
        {
            Gravity = Physics.gravity * gravityPower * 2;
        }
        else
        {
            Gravity = Physics.gravity * (weight/8);
        }
    }

    private void FlipSprite()
    {
        isFacingRight = !isFacingRight;
        Vector3 currentScale = transform.localScale;
        currentScale.x *= -1;
        transform.localScale = currentScale;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Water"))
        {
            inWater = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Water"))
        {
            inWater = false;
        }
    }

    public void HitStamina()
    {
        staminaBarScript.HitPlayer();
    }
}
