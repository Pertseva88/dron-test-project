
using UnityEngine;

public class HighResScreenshot : MonoBehaviour
{
    public int superSize = 4; // множитель качества (4 = 4x выше текущего разрешения)

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P)) // нажмёшь "P" — сохранится скрин
        {
            string filename = $"Screenshot_{System.DateTime.Now:yyyyMMdd_HHmmss}.png";
            ScreenCapture.CaptureScreenshot(filename, superSize);
            Debug.Log($"Saved: {filename}");
        }
    }
}
