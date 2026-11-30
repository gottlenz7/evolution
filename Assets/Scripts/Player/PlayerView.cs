using UnityEngine;

public class PlayerView : MonoBehaviour
{
    public float swayAngle = 0f, swayTimer = 0f;
    public float swayAmount = 15f;
    public float swaySpeed = 5f;
    public float step = 10f;
    public Rigidbody2D rb;
    public Vector3 position => transform.position;

    private Vector3 startRotation;

    void Start()
    {
        startRotation = transform.eulerAngles;
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        swayTimer += Time.deltaTime * swaySpeed;
        float raw = Mathf.Sin(swayTimer) * swayAmount;

        swayAngle = Mathf.Round(raw / step) * step;

        transform.rotation = Quaternion.Euler(0f, 0f, startRotation.z + swayAngle);
    }
}
