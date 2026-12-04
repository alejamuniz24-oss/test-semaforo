using UnityEngine;
using UnityEngine.SceneManagement;

public class cabiar_menu : MonoBehaviour
{
    //Funcion para ir a la escena de gameplay
    public void IrMenu()
    {
        SceneManager.LoadScene("interfaz");
    }
}
