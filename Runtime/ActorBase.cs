using System.Text.RegularExpressions;
using UnityEngine;

[RequireComponent (typeof(Rigidbody))]
public class ActorBase : MonoBehaviour
{
    [SerializeField] Rigidbody body;
    [SerializeField] CapsuleCollider capsule;
    [SerializeField] LayerMask groundMask;
    [SerializeField] float probeStart = 0.25f;   // how high above the sole we start the probe
    [SerializeField] float snapDistance = 0.5f;  // how far we’re allowed to snap down
    [SerializeField] float walkSpeed = 3f, sprintSpeed = 6f, accel = 20f, airAccel = 6f, gravity = 25f;
    protected Vector3 vel; 
    protected bool grounded;

    protected bool isSprinting = false;
    protected void Initialize()
    {
        body = GetComponent<Rigidbody>();
        body.isKinematic = true;
        if(body == null)
        {
            Debug.LogError("You must have a rigidbody on your Actor!");
            return;
        }
    }


    public void MoveTowards(Vector3 wish)
    {
        if (!body || !capsule) return;

        // --- 1) Ground probe from JUST ABOVE the capsule’s sole ---
        float r = Mathf.Max(0.01f, capsule.radius - 0.01f);
        float bottomToCenter = capsule.height * 0.5f - r; // distance from center to bottom of capsule
        Vector3 centerWorld = body.position + capsule.center;

        // Start a little ABOVE the sole so hit.distance includes that "probeStart" padding
        Vector3 origin = centerWorld - Vector3.up * (bottomToCenter - probeStart);
        float maxProbe = probeStart + snapDistance;

        grounded = Physics.SphereCast(
            origin, r - 0.01f, Vector3.down, out var hit,
            maxProbe, groundMask, QueryTriggerInteraction.Ignore
        );

        if (grounded)
        {
            // Keep horizontal velocity compliant with ground
            vel = Vector3.ProjectOnPlane(vel, hit.normal);

            // Snap DOWN only by the overshoot below our probe start
            float down = hit.distance - probeStart;
            if (down > 0f)
                body.MovePosition(body.position + Vector3.down * down);
        }

        // --- 2) Accelerate toward desired horizontal speed ---
        float a = grounded ? accel : airAccel;
        Vector3 target = Vector3.ClampMagnitude(wish, 1f) * (isSprinting ? sprintSpeed : walkSpeed);
        Vector3 hv = new Vector3(vel.x, 0f, vel.z);
        hv = Vector3.MoveTowards(hv, new Vector3(target.x, 0f, target.z), a * Time.fixedDeltaTime);
        vel = new Vector3(hv.x, vel.y, hv.z);

        // --- 3) Gravity (kinematic RB ignores built-in) ---
        vel.y += grounded ? Mathf.Min(vel.y, 0f) : -gravity * Time.fixedDeltaTime;

        // --- 4) Move ---
        body.MovePosition(body.position + vel * Time.fixedDeltaTime);
    }
}

    

