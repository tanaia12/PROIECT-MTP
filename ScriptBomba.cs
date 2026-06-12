using UnityEngine;

public class ScriptBomba : MonoBehaviour
{
    private ManagerJoc managerJoc;
    private float vitezaCurenta;

    void Start()
    {
        managerJoc = FindAnyObjectByType<ManagerJoc>();

        if (managerJoc != null)
        {
            vitezaCurenta = managerJoc.ObtineVitezaCurenta();
        }
        else
        {
            vitezaCurenta = 5f;
        }
    }

    void Update()
    {
        transform.Translate(Vector3.down * vitezaCurenta * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D altObiect)
    {
       
        if (altObiect.CompareTag("Player"))
        {
            if (managerJoc != null)
            {
                
                managerJoc.TerminaJocul();
            }

            
            Destroy(gameObject);
        }

        
        if (altObiect.CompareTag("Podea"))
        {
            Destroy(gameObject);
        }
    }
}