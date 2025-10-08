using UnityEngine;

public class camera : MonoBehaviour
{
    Transform target;
    Vector3 offset;
    public float distance = 5.0f;   // Jarak default dari karakter
    public float minDistance = 2.0f; // Jarak zoom minimum
    public float maxDistance = 10.0f; // Jarak zoom maksimum
    public float zoomSpeed = 2.0f;  // Kecepatan zoom
    public float rotationSpeed = 3.0f;

    private float currentX = 0f;
    private float currentY = 0f;
    void Start()
    {
        target = GameObject.Find("Lady Pirate").transform;
        offset = new Vector3(target.position.x, target.position.y, target.position.z);
        Vector3 angles = transform.eulerAngles;
        currentX = angles.y;
        currentY = angles.x;

        // Kunci kursor di tengah layar (opsional)
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        //offset = Quaternion.AngleAxis(Input.GetAxis("Mouse X") * 3f, Vector3.up) * offset;
        //this.transform.position = target.position + offset;
        //this.transform.LookAt(target);

        currentX += Input.GetAxis("Mouse X") * rotationSpeed;
        currentY -= Input.GetAxis("Mouse Y");
        currentY = Mathf.Clamp(currentY, -20f, 60f);

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        distance -= scroll * zoomSpeed;
        distance = Mathf.Clamp(distance, minDistance, maxDistance);

        // Hitung posisi kamera di belakang karakter
        Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);
        Vector3 dir = new Vector3(0, 0, -distance);
        Vector3 position = target.position + rotation * dir + Vector3.up * 2f; // Naik sedikit agar tidak di kaki

        transform.position = position;
        transform.LookAt(target.position + Vector3.up * 1.5f);
    }
}
