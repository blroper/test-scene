using UnityEngine;

public class ClosingSceneController : MonoBehaviour
{
    [Header("Scenes")]
    [Tooltip("Add the image or empty-object positions in left-to-right order.")]
    [SerializeField] private Transform[] sceneTargets;

    [Header("Camera Movement")]
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private bool allowWrapping;

    private int currentIndex;

    private void Start()
    {
        if (sceneTargets.Length == 0)
        {
            Debug.LogWarning("ClosingSceneController: Add at least one scene target.");
            enabled = false;
            return;
        }

        transform.position = new Vector3(
            sceneTargets[0].position.x,
            sceneTargets[0].position.y,
            transform.position.z);
    }

    private void Update()
    {
        if (sceneTargets.Length == 0)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            MoveToNextScene(1);
        }
        else if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            MoveToNextScene(-1);
        }

        Transform target = sceneTargets[currentIndex];
        Vector3 destination = new Vector3(
            target.position.x,
            target.position.y,
            transform.position.z);

        transform.position = Vector3.Lerp(
            transform.position,
            destination,
            1f - Mathf.Exp(-moveSpeed * Time.deltaTime));
    }

    private void MoveToNextScene(int direction)
    {
        int nextIndex = currentIndex + direction;

        if (allowWrapping)
        {
            currentIndex = (nextIndex + sceneTargets.Length) % sceneTargets.Length;
        }
        else
        {
            currentIndex = Mathf.Clamp(nextIndex, 0, sceneTargets.Length - 1);
        }
    }
}
