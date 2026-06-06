using UnityEngine;

public class RotateObject : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 1f;

    void Update()
    {
        if (gameObject.activeInHierarchy)
        {
            transform.Rotate(10, rotationSpeed * Time.deltaTime, -90);
        }
    }
}