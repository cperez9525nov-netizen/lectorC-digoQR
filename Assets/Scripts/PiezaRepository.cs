using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
 
public class PiezaRepository : MonoBehaviour
{
    private Dictionary<string, PiezaData> indicePiezas = new Dictionary<string, PiezaData>();
    public bool EstaCargado { get; private set; }
    public string ErrorCarga { get; private set; }
    public event Action CatalogoCargado;
    public event Action<string> CargaFallida; // Tercer ejercicio del Minirreto 1
    public int CantidadPiezas => indicePiezas.Count; // Primer ejercicio del Minirreto 1
 
    private void Start()
    {
        StartCoroutine(CargarCatalogoCoroutine());
    }
 
    private IEnumerator CargarCatalogoCoroutine()
    {
        string ruta = Path.Combine(Application.streamingAssetsPath, "piezas.json");
        if (!ruta.Contains("://"))
            ruta = new Uri(ruta).AbsoluteUri; // En Android StreamingAssets es una URI jar:file://;
        Debug.Log($"[PiezaRepository] Cargando catálogo desde: {ruta}");
                                              
        // UnityWebRequest funciona en todas las plataformas
        using (UnityWebRequest request = UnityWebRequest.Get(ruta))
        {
            // Inicia la solicitud y espera a que se complete sin bloquear el hilo principal
            yield return request.SendWebRequest();
 
            // Si no va bien registra un error
            if (request.result != UnityWebRequest.Result.Success)
            {
                RegistrarErrorCarga($"Error al cargar el catálogo: {request.error}");
                yield break;
            }
 
            // Se obtiene el contenido como texto
            string jsonText = request.downloadHandler.text;
            CatalogoPiezas catalogo;
            
            // Se intenta deserializar el JSON a un objeto CatalogoPiezas
            try
            {
                catalogo = JsonUtility.FromJson<CatalogoPiezas>(jsonText);
            }
            catch (ArgumentException e)
            {
                RegistrarErrorCarga($"JSON del catálogo inválido: {e.Message}");
                yield break;
            }

            if (catalogo == null || catalogo.piezas == null)
            {
                RegistrarErrorCarga("El catálogo no contiene una lista de piezas válida.");
                yield break;
            }
 
            indicePiezas.Clear();
            foreach (PiezaData pieza in catalogo.piezas)
            {

                if (pieza != null && !string.IsNullOrWhiteSpace(pieza.numeroSerie))
                {
                    if (indicePiezas.ContainsKey(pieza.numeroSerie.Trim())) // Segundo ejercicio del Minirreto 1
                    {
                        Debug.LogWarning("Ya existe ese número de serie.");
                    }
                    indicePiezas[pieza.numeroSerie.Trim()] = pieza;
                }
                    
                
            }
 
            EstaCargado = true;
            Debug.Log($"[PiezaRepository] Catálogo cargado: {indicePiezas.Count} piezas indexadas.");
            CatalogoCargado?.Invoke();
        }
    }

    private void RegistrarErrorCarga(string error)
    {
        ErrorCarga = error;
        Debug.LogError($"[PiezaRepository] {ErrorCarga}");

        CargaFallida?.Invoke(error); // Tercer ejercicio del Minirreto 1
    }
 
    public PiezaData BuscarPorNumeroSerie(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return null;
        indicePiezas.TryGetValue(id.Trim(), out PiezaData resultado);
        return resultado;
    }
 
    public IEnumerable<PiezaData> ObtenerTodas() => indicePiezas.Values;
}