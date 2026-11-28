using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BasketController : MonoBehaviour
{
    public float moveSpeed = 20f;
    public Director director;
    private Rigidbody body;
    private Vector3 target;
    private Vector3 velocity;
    private Camera playCamera;
    private float defaultCameraSize;

    void Awake()
    {
        // FBX pivot and import axes differ from the board's world coordinates.
        Transform model = transform.GetChild(0);
        Renderer[] renderers = model.GetComponentsInChildren<Renderer>();
        Bounds bounds = ModelBounds(renderers);
        model.localScale *= 2.1f / Mathf.Max(bounds.size.x, bounds.size.z);
        bounds = ModelBounds(renderers);
        model.position += transform.position - new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
        var opening = GetComponent<BoxCollider>();
        opening.center = Vector3.up * Mathf.Clamp(bounds.size.y * 0.65f, 0.4f, 1.3f);
    }

    static Bounds ModelBounds(Renderer[] renderers)
    {
        Bounds bounds = renderers[0].bounds;
        foreach (Renderer part in renderers) bounds.Encapsulate(part.bounds);
        return bounds;
    }

    void Start()
    {
        body = GetComponent<Rigidbody>();
        playCamera = Camera.main;
        defaultCameraSize = playCamera.orthographicSize;
        target = body.position;
    }

    void Update()
    {
        if (!director.IsPlaying) return;
        // Keep the outer tiles visible when a phone rotates to portrait.
        playCamera.orthographicSize = Mathf.Max(defaultCameraSize, 4.8f / playCamera.aspect);
        Vector2 pointer;
        if (Input.touchCount > 0) pointer = Input.GetTouch(0).position;
        else if (Input.GetMouseButton(0)) pointer = Input.mousePosition;
        else return;

        Ray ray = playCamera.ScreenPointToRay(pointer);
        Plane board = new Plane(Vector3.up, new Vector3(0, -0.2f, 0));
        if (!board.Raycast(ray, out float distance)) return;
        Vector3 point = ray.GetPoint(distance);
        target = new Vector3(CellCenter(point.x), body.position.y, CellCenter(point.z));
    }

    private static float CellCenter(float value)
    {
        return Mathf.Clamp(Mathf.RoundToInt(value / Factory.CellSize), -1, 1) * Factory.CellSize;
    }

    void FixedUpdate()
    {
        if (!director.IsPlaying) return;

        Vector3 next = Vector3.SmoothDamp(body.position, target, ref velocity,
            0.08f, moveSpeed, Time.fixedDeltaTime);
        next.x = Mathf.Clamp(next.x, -Factory.CellSize, Factory.CellSize);
        next.z = Mathf.Clamp(next.z, -Factory.CellSize, Factory.CellSize);
        body.MovePosition(next);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!director.IsPlaying || !other.TryGetComponent(out FallingItem item)) return;
        if (!item.TryCatch()) return;
        director.CatchItem(item.CompareTag("Apple"));
    }
}
