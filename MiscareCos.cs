using UnityEngine;

public class MiscareCos : MonoBehaviour
{
    public float viteza = 10f;
    public float limitaEcran = 6.5f; 

    void Update()
    {
      
        float miscareOrizontala = Input.GetAxis("Horizontal");

        
        Vector3 pozitieNoua = transform.position + Vector3.right * miscareOrizontala * viteza * Time.deltaTime;

       
        pozitieNoua.x = Mathf.Clamp(pozitieNoua.x, -limitaEcran, limitaEcran);

        transform.position = pozitieNoua;
    }

    void OnTriggerEnter2D(Collider2D altObiect)
    {
       
        ManagerJoc manager = FindAnyObjectByType<ManagerJoc>();

        if (manager != null)
        {
            if (altObiect.gameObject.name.ToLower().Contains("bomba"))
            {
                manager.TerminaJocul(); 
                Destroy(altObiect.gameObject);
            }
            
            else if (altObiect.gameObject.name.ToLower().Contains("ban") || altObiect.gameObject.name.ToLower().Contains("coin"))
            {
                manager.AdaugaPuncte(5);
                Destroy(altObiect.gameObject);
            }
          
            else if (altObiect.gameObject.name.ToLower().Contains("mar") || altObiect.gameObject.name.ToLower().Contains("apple"))
            {
                manager.AdaugaPuncte(1);
                Destroy(altObiect.gameObject);
            }
        }
    }
}