using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Tooltip("Скільки секунд триває повний день (360°)")]
    public float dayDuration = 60f;

    void Update()
    {
        // скільки градусів крутити за секунду
        float rotationSpeed = 360f / dayDuration;

        // обертаємо світло по X (як сонце сходить/заходить)
        transform.Rotate(Vector3.right * rotationSpeed * Time.deltaTime);
    }
}