using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Movement Settings")]
    public float acceleration = 12f;
    public float deceleration = 6f;
    public float rotateSpeed = 10f;




    [Header("Components")]
    public Rigidbody rb;
    public Animator animator;
    public Collider colliderKick;

    private Vector3 currentVelocity;
    private Vector3 inputDir;
    private float velocity;
    private bool hasBall;
    private SoccerBall currentSoccerBall;


    void Start()
    {
        if (rb == null) rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    void Update()
    {

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        inputDir = new Vector3(h, 0, v).normalized;

        Vector3 targetVelocity = inputDir * velocity * acceleration;

        if (inputDir.sqrMagnitude > 0.1f)
        {
            currentVelocity = Vector3.Lerp(
                currentVelocity,
                targetVelocity,
                Time.deltaTime * acceleration
            );
            if (velocity < 1)
            {
                velocity += Time.deltaTime * acceleration;
                velocity = Mathf.Clamp(velocity, 0, 1);

            }

        }
        else
        {
            currentVelocity = Vector3.Lerp(
                currentVelocity,
                Vector3.zero,
                Time.deltaTime * deceleration
            );
            if (velocity > 0)
            {
                velocity = currentVelocity.magnitude / deceleration;
                velocity = Mathf.Clamp(velocity, 0, 1);
            }
        }

        if (currentVelocity.sqrMagnitude > 0.1f)
        {
            Quaternion targetRot = Quaternion.LookRotation(currentVelocity);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * rotateSpeed);
        }
        animator.SetFloat("Velocity", velocity);
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + currentVelocity * Time.fixedDeltaTime);
    }


    private void OnTriggerEnter(Collider other)
    {
        if(other.GetComponent<SoccerBall>() != null && !hasBall)
        {
            hasBall = true;
            currentSoccerBall = other.GetComponent<SoccerBall>();
            UIManager.Instance.ShowButton(ButtonType.Btn_Kick, 0.2f, () =>
            {
                currentSoccerBall.Kick();

                CameraManager.Instance.ActiveBallCamera(currentSoccerBall.gameObject);
            });
        }
    }
    private void OnTriggerExit(Collider other) {
        if (other.GetComponent<SoccerBall>() != null && hasBall)
        {
            hasBall = false;
            UIManager.Instance.HideButton(ButtonType.Btn_Kick, 0.2f);
            currentSoccerBall = null;
            UIManager.Instance.ClearOnClickAction(ButtonType.Btn_Kick);

        }
    }
}
