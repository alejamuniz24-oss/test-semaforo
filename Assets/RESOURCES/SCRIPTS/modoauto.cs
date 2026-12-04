using UnityEngine;
using System.Collections;
public class modoauto : MonoBehaviour
{
    public GameObject[] bloquecolores;
    public bool flag;
    private Coroutine miCoroutina;

   private IEnumerator CorrutinaRotarAutomatico()
   {
        CambiarARojo();
        yield return new WaitForSeconds(0.5F);
        CambiarAAmarillo();
        yield return new WaitForSeconds(0.5F);
        CambiarAVerde();
        yield return new WaitForSeconds(0.5F);
        flag = false;
        RotarAutomatico();
   }
   public void RotarAutomatico()
   {
        if (flag == false)
        {
            flag = true;
            miCoroutina = StartCoroutine(CorrutinaRotarAutomatico());
        }
    }
   public void DetenerModoAuto()
    {
        if (flag == true)
        {
            
            StopCoroutine(miCoroutina);
            flag = false;
        }

    }
    public void DenetenerUnaCoroutina()
    {
        if (flag == true)
        {
            flag = false;
            StopCoroutine(miCoroutina);
            miCoroutina = null;
        }
    }
    public void CambiarARojo()
    {
        //Enciendo el indice del array de bloques, que es el rojo
        bloquecolores[0].SetActive(true);
        bloquecolores[1].SetActive(false);
        bloquecolores[2].SetActive(false);

    }

    public void CambiarAAmarillo()
    {
        bloquecolores[1].SetActive(true);
        bloquecolores[0].SetActive(false);
        bloquecolores[2].SetActive(false);
    }

    public void CambiarAVerde()
    {
        bloquecolores[2].SetActive(true);
        bloquecolores[0].SetActive(false);
        bloquecolores[1].SetActive(false);
    }
}