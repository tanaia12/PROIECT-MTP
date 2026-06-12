using UnityEngine;
using UnityEngine.SceneManagement; 

public class MeniuPrincipal : MonoBehaviour
{
    public void PornesteJocul()
    {
        
        SceneManager.LoadScene("SampleScene");
    }

    public void InchideJocul()
    {
        Application.Quit();
        Debug.Log("Jocul s-a închis!");
    }
}