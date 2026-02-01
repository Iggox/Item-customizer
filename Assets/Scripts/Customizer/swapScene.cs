using UnityEngine;
using UnityEngine.SceneManagement;
using System.Threading.Tasks;


public class swapScene : MonoBehaviour
{
    public void loginScreen()
    {
        changeScene("loginScene");
    }
    public static async void changeScene(string scene)
    {
        Debug.Log("Cambiando de escena.");
        await Task.Delay(3000);
        SceneManager.LoadScene(scene);
    }
    public async void closeApp()
    {
        Debug.Log("Saliendo de la aplicación.");
        await Task.Delay(2000);
        Application.Quit();
    }
}
