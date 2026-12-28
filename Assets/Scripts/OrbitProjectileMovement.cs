using UnityEngine;

public sealed class OrbitProjectileMovement : IProjectileMovement
{
    private readonly Transform center;
    private readonly float radius;
    private readonly float angularSpeed;
    private float angle;
    private float height;
    private bool originalGravity;

    public OrbitProjectileMovement(Transform center, float radius, float angularSpeed)
    {
        this.center = center;
        this.radius = radius;
        this.angularSpeed = angularSpeed;
    }

    public void Begin(Rigidbody body)
    {
        originalGravity = body.useGravity;
        body.useGravity = false;
        Vector3 offset = body.position - center.position;
        angle = Mathf.Atan2(offset.x, offset.z);
        height = offset.y;
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        body.position = GetPosition();
    }

    public void Step(Rigidbody body, float deltaTime)
    {
        if (center == null || deltaTime <= 0f)
        {
            body.linearVelocity = Vector3.zero;
            return;
        }

        angle = Mathf.Repeat(angle + angularSpeed * Mathf.Deg2Rad * deltaTime, 2f * Mathf.PI);
        body.linearVelocity = (GetPosition() - body.position) / deltaTime;
    }

    public void End(Rigidbody body)
    {
        if (body == null) return;
        body.useGravity = originalGravity;
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
    }

    private Vector3 GetPosition()
    {
        return center.position + new Vector3(
            Mathf.Sin(angle) * radius, height, Mathf.Cos(angle) * radius);
    }
}
