using System.Collections.Generic;
using UnityEngine;

public class RutaLoader : MonoBehaviour
{
    [System.Serializable]
    public class Coordenada
    {
        public float lat;
        public float lng;

        public Coordenada(float lat, float lng)
        {
            this.lat = lat;
            this.lng = lng;
        }
    }

    public string nombreArchivoCSV = "ruta_optima"; // sin extensión .csv
    public Vector3 puntoReferencia = Vector3.zero; // posición inicial en Unity
    public float escala = 1f; // para convertir grados a metros/aproximación

    public AvatarMover avatarMover; // asigna esto desde el inspector o en Start()

    void Start()
    {
        List<Coordenada> coordenadas = LeerRutaDesdeCSV(nombreArchivoCSV);
        List<Vector3> ruta = ConvertirACoordenadasUnity(coordenadas);

        if (avatarMover != null)
        {
            avatarMover.rutaPuntos = ruta;
            avatarMover.enabled = true;
        }
    }

    public List<Coordenada> LeerRutaDesdeCSV(string nombre)
    {
        List<Coordenada> ruta = new List<Coordenada>();

        TextAsset archivo = Resources.Load<TextAsset>(nombre);
        if (archivo == null)
        {
            Debug.LogError("Archivo CSV no encontrado en Resources.");
            return ruta;
        }

        string[] lineas = archivo.text.Split('\n');

        for (int i = 1; i < lineas.Length; i++) // desde 1 para saltar encabezado
        {
            if (string.IsNullOrWhiteSpace(lineas[i])) continue;

            string[] datos = lineas[i].Split(',');
            if (datos.Length >= 2 &&
                float.TryParse(datos[0], out float lat) &&
                float.TryParse(datos[1], out float lng))
            {
                ruta.Add(new Coordenada(lat, lng));
            }
        }

        return ruta;
    }

    public List<Vector3> ConvertirACoordenadasUnity(List<Coordenada> coordenadas)
    {
        List<Vector3> puntos = new List<Vector3>();

        if (coordenadas.Count == 0) return puntos;

        // Usamos la primera coordenada como origen (0,0,0 en Unity)
        float lat0 = coordenadas[0].lat;
        float lng0 = coordenadas[0].lng;

        foreach (var coord in coordenadas)
        {
            float dx = (coord.lng - lng0) * escala;
            float dz = (coord.lat - lat0) * escala;

            Vector3 punto = puntoReferencia + new Vector3(dx, 0f, dz);
            puntos.Add(punto);
        }

        return puntos;
    }
}
