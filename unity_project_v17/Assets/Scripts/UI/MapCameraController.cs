using UnityEngine;

namespace MedievalEmpires.UI
{
    public class MapCameraController : MonoBehaviour
    {
        [SerializeField] private float panSpeed = 0.02f;
        [SerializeField] private float zoomSpeed = 0.5f;
        [SerializeField] private float minZoom = 3f;
        [SerializeField] private float maxZoom = 15f;

        private Camera cam;
        private Vector2 lastPointer;
        private bool dragging;

        private void Awake() => cam = GetComponent<Camera>();

        private void Update()
        {
            HandleMouse();
            HandleTouch();
            HandleZoom();
        }

        private void HandleMouse()
        {
            if (Input.GetMouseButtonDown(0)) { lastPointer = Input.mousePosition; dragging = true; }
            if (Input.GetMouseButtonUp(0)) dragging = false;
            if (dragging && Input.GetMouseButton(0))
            {
                Vector2 delta = (Vector2)Input.mousePosition - lastPointer;
                cam.transform.position -= new Vector3(delta.x, delta.y, 0) * panSpeed * Time.deltaTime;
                lastPointer = Input.mousePosition;
            }
        }

        private void HandleTouch()
        {
            if (Input.touchCount != 1) return;
            Touch t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Moved)
                cam.transform.position -= new Vector3(t.deltaPosition.x, t.deltaPosition.y, 0) * panSpeed * Time.deltaTime;
        }

        private void HandleZoom()
        {
            float scroll = Input.mouseScrollDelta.y;
            if (Input.touchCount == 2)
            {
                Touch a = Input.GetTouch(0), b = Input.GetTouch(1);
                Vector2 prevA = a.position - a.deltaPosition;
                Vector2 prevB = b.position - b.deltaPosition;
                scroll = (Vector2.Distance(a.position, b.position) -
                          Vector2.Distance(prevA, prevB)) * 0.01f;
            }

            if (Mathf.Abs(scroll) > 0.001f)
                cam.orthographicSize = Mathf.Clamp(cam.orthographicSize - scroll * zoomSpeed, minZoom, maxZoom);
        }
    }
}
