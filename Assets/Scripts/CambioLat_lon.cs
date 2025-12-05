using UnityEngine;
using CesiumForUnity; 
using System;
using System.Globalization;

public class ActualizarGeorreferencia : MonoBehaviour
{
    public CesiumGeoreference cesiumGeoreference;

    void Start()
    {
        if (cesiumGeoreference == null)
        {
            Debug.LogError("Falta asignar CesiumGeoreference.");
            return;
        }

        TextAsset csvFile = Resources.Load<TextAsset>("ruta_optima");

        if (csvFile == null)
        {
            Debug.LogError("No se encontró el archivo ruta_optima.csv en Resources.");
            return;
        }

        string[] lines = csvFile.text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

        if (lines.Length < 2)
        {
            Debug.LogError("El archivo CSV no contiene coordenadas válidas.");
            return;
        }

        string[] firstLine = lines[1].Split(',');

        if (firstLine.Length >= 2 &&
            float.TryParse(firstLine[0], NumberStyles.Float, CultureInfo.InvariantCulture, out float lat) &&
            float.TryParse(firstLine[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float lon))
        {
            cesiumGeoreference.latitude = lat;
            cesiumGeoreference.longitude = lon;

            Debug.Log($"[CESIUM] Latitud actualizada a: {lat}, Longitud a: {lon}");
        }
        else
        {
            Debug.LogError("La primera línea del CSV no tiene coordenadas válidas.");
        }
    }
}
