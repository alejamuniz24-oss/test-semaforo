using UnityEngine;
using UnityEngine.SceneManagement;

public class cabiar_menu_principa : MonoBehaviour
{
    //Funcion para ir a la escena de gameplay
    public void Irgameplay()
    {
        SceneManager.LoadScene("gameplay");
    }
}
