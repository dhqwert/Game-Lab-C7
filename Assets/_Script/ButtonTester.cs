using UnityEngine;

public class ButtonTester : MonoBehaviour
{
    // Hàm này chạy khi bấm nút Start
    public void OnStartClicked()
    {
        Debug.Log("Người chơi đã bấm nút START!");
    }

    // Hàm này chạy khi bấm nút Options
    public void OnOptionsClicked()
    {
        Debug.Log("Người chơi đã mở bảng OPTIONS!");
    }

    // Hàm này chạy khi bấm nút Exit
    public void OnExitClicked()
    {
        Debug.Log("Người chơi muốn THOÁT GAME!");
    }
}