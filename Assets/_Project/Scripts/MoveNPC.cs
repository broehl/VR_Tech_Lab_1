using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class MoveNPC : MonoBehaviour
{
    [SerializeField] private Transform destination;

    private Animator anim;
    private NavMeshAgent agent;

    private Vector2 smoothDeltaPosition = Vector2.zero;
    private Vector2 velocity = Vector2.zero;

    void Start()
    {
        anim = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();

        anim.applyRootMotion = true;    // we use the motion from the animation in order to avoid foot-sliding
        agent.updatePosition = false;   // we move the agent, not the other way around
        agent.updateRotation = true;    // we let the agent figure out the rotation (could set to false to use anim)
    }

    void Update()
    {
        if (destination) agent.SetDestination(destination.position);   // this will be set by game logic
        // find agent's displacement from our current position and transform it into our local coordinate system
        Vector3 worldDeltaPosition = agent.nextPosition - transform.position;
        worldDeltaPosition.y = 0;  // only plan path in 2D
        Vector3 localDeltaPosition = transform.InverseTransformDirection(worldDeltaPosition);
        Vector2 deltaPosition = new Vector2(localDeltaPosition.x, localDeltaPosition.z);

        // apply a low-pass filter to the position change
        float smoothing = Mathf.Min(1.0f, Time.deltaTime / 0.1f);
        smoothDeltaPosition = Vector2.Lerp(smoothDeltaPosition, deltaPosition, smoothing);

        // compute velocity (note check to prevent division by zero if game is paused)
        if (Time.deltaTime > 0) velocity = smoothDeltaPosition / Time.deltaTime;

        // slow down as we approach the target
        if (agent.remainingDistance <= agent.stoppingDistance)
        {
            velocity = Vector2.Lerp(Vector2.zero, velocity, agent.remainingDistance / agent.stoppingDistance);
        }

        // update the Animator parameters
        anim.SetBool("Moving", velocity.magnitude > 0.5f && agent.remainingDistance > agent.stoppingDistance);
        anim.SetFloat("VelX", velocity.x);
        anim.SetFloat("VelZ", velocity.y);

        // smoothly reduce the distance to where it should be
        if (worldDeltaPosition.magnitude > agent.radius * 0.5f)
        {
            transform.position = Vector3.Lerp(anim.rootPosition, agent.nextPosition, smoothing);
        }
    }

    void OnAnimatorMove()
    {
        Vector3 rootPosition = anim.rootPosition;
        rootPosition.y = agent.nextPosition.y;
        transform.position = rootPosition;
        agent.nextPosition = rootPosition;
        if (!agent.updateRotation) transform.rotation = anim.rootRotation;
    }
}
