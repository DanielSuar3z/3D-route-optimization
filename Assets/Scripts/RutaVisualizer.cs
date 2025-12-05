using UnityEngine;
using System.Collections.Generic;

public class GeoPathRenderer : MonoBehaviour
{
    public LineRenderer lineRenderer;

    // Punto de referencia (primer punto de tu ruta)
    private Vector2 referencePoint = new Vector2(34.1016712f, -118.338568f);

    // Factor de escala: metros por grado (ajustado para latitud ~34°)
    private float metersPerDegreeLat = 111320f;
    private float metersPerDegreeLon;

    // Altura fija en el eje Y (ajustable en el Inspector)
    public float fixedHeight = 62f;

    void Start()
    {
        // Calcular metros por grado de longitud (depende de la latitud)
        metersPerDegreeLon = Mathf.Cos(Mathf.Deg2Rad * referencePoint.x) * 111320f;

        // Ejemplo: Tus puntos de ruta
        List<Vector2> geoPoints = new List<Vector2>()
        {
            new Vector2(34.1016712f, -118.338568f),
            new Vector2(34.1015536f, -118.3372725f),
            // ... Agrega todos tus puntos aquí
            new Vector2(34.0979953f, -118.3332271f)
        };

        RenderPath(geoPoints);
    }

    void RenderPath(List<Vector2> geoPoints)
    {
        if (lineRenderer == null)
        {
            Debug.LogError("LineRenderer no asignado!");
            return;
        }

        lineRenderer.positionCount = geoPoints.Count;

        for (int i = 0; i < geoPoints.Count; i++)
        {
            Vector3 worldPos = GeoToWorldPosition(geoPoints[i]);
            lineRenderer.SetPosition(i, worldPos);
        }
    }

    Vector3 GeoToWorldPosition(Vector2 geoCoord)
    {
        float deltaLat = geoCoord.x - referencePoint.x;
        float deltaLon = geoCoord.y - referencePoint.y;

        float x = deltaLon * metersPerDegreeLon;
        float z = deltaLat * metersPerDegreeLat;

        return new Vector3(x, fixedHeight, z); // Altura fija en Y
    }
}