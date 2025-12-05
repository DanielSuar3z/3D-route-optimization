using UnityEngine;

public class Line : MonoBehaviour
{
    public LineRenderer MiLinea;
    void Start()
    {
        MiLinea.endColor = Color.darkGoldenRod;
        MiLinea.positionCount = 3;
        MiLinea.SetPosition(0, new Vector3(402, 165, -827));
        MiLinea.SetPosition(1, new Vector3(120, 100, 12));
        MiLinea.SetPosition(2, new Vector3(300, 170, -700));       
    }

}
