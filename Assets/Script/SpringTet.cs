using UnityEngine;

public class SpringTet : MonoBehaviour
{
    [SerializeField] float force = 50f;
    [SerializeField] Transform anchor;
    private Rigidbody rb;
    private LineRenderer lineRenderer;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 2;
    }

    // Update is called once per frame
    void Update()
    {
        lineRenderer.SetPosition(0, anchor.position);
        lineRenderer.SetPosition(1, transform.position);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector3.forward * force, ForceMode.Impulse);
        }
    }
}
