using UnityEngine;

public class DotProduct : MonoBehaviour
{
    public Transform player;
    public float FOV = 45f;

    // Update is called once per frame
    void Update()
    {
        CheckPlayerFront();
        CheckFOV();
    }

    void CheckPlayerFront()
    {
        Vector3 toPlayer = (player.position - transform.position).normalized;
        float dot = Vector3.Dot(transform.forward, toPlayer);

        if (dot > 0) Debug.Log("He is in front of you");
        else Debug.Log("He's not in front of you");

        Debug.Log(HitFromFront(toPlayer));

    }

    void CheckFOV()
    {
        Vector3 toPlayer = (player.position - transform .position).normalized;
        float dot = Vector3.Dot(transform.forward, toPlayer);

        float threshold = Mathf.Cos(FOV * Mathf.Deg2Rad);

        if (dot > threshold) Debug.Log("He's inside the FOV");
        else Debug.Log("He's not inside the FOV");
    }

    public bool HitFromFront(Vector3 hitDirection)
    {
        hitDirection.Normalize();
        float dot = Vector3.Dot(transform.forward, hitDirection);
        return dot > 0;
    }

    private void OnDrawGizmos()
    {
        if (player == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, transform.position + transform.forward * 3);

        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, player.position);

        Gizmos.color = Color.green;
        Quaternion leftRot = Quaternion.Euler(0, -FOV, 0);
        Quaternion rightROT = Quaternion.Euler(0, FOV, 0);

        Gizmos.DrawLine(transform.position, transform.position + leftRot * transform.forward * 3);
        Gizmos.DrawLine(transform.position, transform.position + rightROT * transform.forward * 3);
    }
}
