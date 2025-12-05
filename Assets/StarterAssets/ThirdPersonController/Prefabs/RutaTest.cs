using System.Collections.Generic;
using UnityEngine;
using CesiumForUnity;

public class RutaTest : MonoBehaviour
{
    public GameObject avatar; // arrástralo desde el editor
    public CesiumGlobeAnchor cesiumAnchorPrefab; // prefab de punto
    public RutaLoader rutaLoader; // referencia al componente RutaLoader

    void Start()
    {
        List<RutaLoader.Coordenada> coordenadas = rutaLoader.LeerRutaDesdeCSV("ruta_optima");

        List<Vector3> posiciones = new List<Vector3>();

        foreach (var coord in coordenadas)
        {
            var anchor = Instantiate(cesiumAnchorPrefab);
            anchor.latitude = coord.lat;
            anchor.longitude = coord.lng;
            anchor.height = 0;
            posiciones.Add(anchor.gameObject.transform.position);
        }

        AvatarMover mover = avatar.GetComponent<AvatarMover>();
        mover.rutaPuntos = posiciones;
    }
}


