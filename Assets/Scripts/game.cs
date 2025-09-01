using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class game : MonoBehaviour

{
    public GameObject chesspiece;
    void Start()
    {
        // Functions(paramterter1,parameter 2)
        Instantiate(chesspiece, new Vector3(0, 0, -1), Quaternion.identity);
    }
    
}
