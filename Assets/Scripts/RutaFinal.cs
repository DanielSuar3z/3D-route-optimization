using UnityEngine;
using System;
using System.Collections.Generic;

public class RoutePlotter : MonoBehaviour
{
    public LineRenderer lineRenderer;

    private double originLat;
    private double originLon;

    private const float baseHeight = 230f; // Altura de la ruta

    private List<Vector2> gpsCoordinates = new List<Vector2>();

    void Start()
    {
        CargarCoordenadasDesdeCSV();
        if (gpsCoordinates.Count == 0)
        {
            Debug.LogWarning("No se cargaron coordenadas GPS.");
            return;
        }

        // Tomar los primeros datos como origen
        originLat = gpsCoordinates[0].x;
        originLon = gpsCoordinates[0].y;

        Debug.Log($"Origen establecido en Latitud: {originLat}, Longitud: {originLon}");


        if (gpsCoordinates.Count == 0)
        {
            Debug.LogWarning("No se cargaron coordenadas GPS.");
            return;
        }

        Vector3[] localPositions = new Vector3[gpsCoordinates.Count];

        for (int i = 0; i < gpsCoordinates.Count; i++)
        {
            Vector2 gps = gpsCoordinates[i];
            Debug.Log($"Coordenada GPS {i}: Latitud = {gps.x}, Longitud = {gps.y}");

            Vector3 position = LatLonToUnity(gps.x, gps.y);
            localPositions[i] = position;

            Debug.Log($"Posici�n Unity {i}: X = {position.x}, Y = {position.y}, Z = {position.z}");
        }

        lineRenderer.positionCount = localPositions.Length;
        lineRenderer.SetPositions(localPositions);
    }

    void CargarCoordenadasDesdeCSV()
    {
        TextAsset csvFile = Resources.Load<TextAsset>("ruta_optima");

        if (csvFile == null)
        {
            Debug.LogError("No se encontr� el archivo CSV en Resources.");
            return;
        }

        string[] lines = csvFile.text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

        for (int i = 1; i < lines.Length; i++) // Suponiendo que hay encabezado
        {
            string[] values = lines[i].Split(',');

            if (values.Length >= 2 &&
                float.TryParse(values[0], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float lat) &&
                float.TryParse(values[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float lon))
            {
                gpsCoordinates.Add(new Vector2(lat, lon));
            }
            else
            {
                Debug.LogWarning($"L�nea inv�lida en el CSV (l�nea {i + 1}): {lines[i]}");
            }
        }

        Debug.Log($"Total de coordenadas cargadas: {gpsCoordinates.Count}");
    }

    // Convierte lat/lon a coordenadas locales XZ (en metros) desde el origen
    private Vector3 LatLonToUnity(double lat, double lon)
    {
        // Aproximaciones locales para proyecci�n plana
        double metersPerDegreeLat = 111320.0;
        double metersPerDegreeLon = 40075000 * Math.Cos(originLat * Math.PI / 180.0) / 360.0;

        double deltaLat = lat - originLat;
        double deltaLon = lon - originLon;

        float x = (float)(deltaLon * metersPerDegreeLon);
        float z = (float)(deltaLat * metersPerDegreeLat);

        return new Vector3(x, baseHeight, z);
    }
}
