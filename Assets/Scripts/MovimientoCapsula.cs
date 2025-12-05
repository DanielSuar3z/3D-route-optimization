using UnityEngine;
using System;
using System.Collections.Generic;

public class MoveAlongPath : MonoBehaviour
{
    public float speed = 20f; // Velocidad de movimiento
    private Vector3[] pathPoints;
    private int currentPointIndex = 0;
    public Transform cameraTransform;
    public Vector3 cameraOffset = new Vector3(0, 5, -10); // Altura y distancia
    private double originLat;
    private double originLon;

    private const float baseHeight = 250f; // Altura del avatar
    //165
    void Start()
    {
        List<Vector2> gpsCoordinates = CargarCoordenadasDesdeCSV();

        if (gpsCoordinates.Count == 0)
        {
            Debug.LogWarning("No se encontraron coordenadas para el movimiento.");
            return;
        }
        // Establecer origen dinámico a partir del primer punto GPS
        originLat = gpsCoordinates[0].x;
        originLon = gpsCoordinates[0].y;

        pathPoints = new Vector3[gpsCoordinates.Count];

        for (int i = 0; i < gpsCoordinates.Count; i++)
        {
            Vector2 gps = gpsCoordinates[i];
            Debug.Log($"[AVATAR] Coordenada GPS {i}: Latitud = {gps.x}, Longitud = {gps.y}");

            Vector3 position = LatLonToUnity(gps.x, gps.y);
            pathPoints[i] = position;

            Debug.Log($"[AVATAR] Posición Unity {i}: X = {position.x}, Y = {position.y}, Z = {position.z}");
        }

        transform.position = pathPoints[0];
    }

    void Update()
    {
        if (pathPoints == null || pathPoints.Length == 0) return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            pathPoints[currentPointIndex],
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, pathPoints[currentPointIndex]) < 0.01f)
        {
            currentPointIndex++;
            if (currentPointIndex >= pathPoints.Length)
            {
                Debug.Log("[AVATAR] Recorrido completado.");
                enabled = false;
            }
        }

        if (cameraTransform != null)
        {
            cameraTransform.position = transform.position + cameraOffset;
            cameraTransform.LookAt(transform.position); // opcional: que siempre lo mire
        }
    }

    private List<Vector2> CargarCoordenadasDesdeCSV()
    {
        List<Vector2> coordinates = new List<Vector2>();
        TextAsset csvFile = Resources.Load<TextAsset>("ruta_optima");

        if (csvFile == null)
        {
            Debug.LogError("No se encontró el archivo ruta_optima.csv en Resources.");
            return coordinates;
        }

        string[] lines = csvFile.text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

        for (int i = 1; i < lines.Length; i++)
        {
            string[] values = lines[i].Split(',');

            if (values.Length >= 2 &&
                float.TryParse(values[0], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float lat) &&
                float.TryParse(values[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float lon))
            {
                coordinates.Add(new Vector2(lat, lon));
            }
            else
            {
                Debug.LogWarning($"[AVATAR] Línea inválida (línea {i + 1}): {lines[i]}");
            }
        }

        Debug.Log($"[AVATAR] Total de coordenadas cargadas: {coordinates.Count}");
        return coordinates;
    }

    private Vector3 LatLonToUnity(double lat, double lon)
    {
        double metersPerDegreeLat = 111320.0;
        double metersPerDegreeLon = 40075000 * Math.Cos(originLat * Math.PI / 180.0) / 360.0;

        double deltaLat = lat - originLat;
        double deltaLon = lon - originLon;

        float x = (float)(deltaLon * metersPerDegreeLon);
        float z = (float)(deltaLat * metersPerDegreeLat);

        return new Vector3(x, baseHeight, z);
    }
}
