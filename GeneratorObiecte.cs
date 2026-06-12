using UnityEngine;

public class GeneratorObiecte : MonoBehaviour
{
   
    public GameObject[] obiecteDeGenerat;

    public float intervalGenerare = 1f; 
    public float limitaEcran = 6.5f;

    void Start()
    {
       
        InvokeRepeating("GenereazaObiectAleatoriu", 0.5f, intervalGenerare);
    }

    void GenereazaObiectAleatoriu()
    {
       
        float xAleatoriu = Random.Range(-limitaEcran, limitaEcran);
        Vector3 pozitie = new Vector3(xAleatoriu, 6f, 0f);

        
       
        int indexAleatoriu = Random.Range(0, obiecteDeGenerat.Length);

        
        Instantiate(obiecteDeGenerat[indexAleatoriu], pozitie, Quaternion.identity);
    }
}