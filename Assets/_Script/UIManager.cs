using UnityEngine;
using UnityEngine.SceneManagement; // Thư viện dùng để quản lý Scene

public class UIManager : MonoBehaviour
{
    // Biến này để chứa cái Panel Options của bạn
    public GameObject optionsPanel;

    // Chức năng: Bắt đầu game
    public void StartGame()
    {
        // Load Scene có Index = 1 (chính là GameScene bạn vừa ném vào Build Settings)
        SceneManager.LoadScene(1);
    }

    // Chức năng: Mở bảng Options
    public void OpenOptions()
    {
        optionsPanel.SetActive(true); // Bật Panel lên
    }

    // Chức năng: Đóng bảng Options
    public void CloseOptions()
    {
        optionsPanel.SetActive(false); // Tắt Panel đi
    }

    // Chức năng: Thoát game
    public void ExitGame()
    {
        // Lệnh này sẽ đóng app khi bạn chơi trên điện thoại hoặc bản PC (.exe)
        Application.Quit();
        
        // Vì Application.Quit() không có tác dụng khi chạy thử trong Unity Editor, 
        // ta in thêm dòng log để biết nó đã chạy thành công.
        Debug.Log("Thoát Game!"); 
    }
}