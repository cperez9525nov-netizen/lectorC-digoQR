using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QRGeneratorController : MonoBehaviour
{
    [SerializeField] private PiezaRepository piezaRepository;
    [SerializeField] private TextMeshProUGUI piezaTexto;
    [SerializeField] private QRGenerator qrGenerator;
    [SerializeField] private RawImage qrImage;
    [SerializeField] private Button exportarBoton;

    List<PiezaData> piezas = new List<PiezaData>();
    private int indiceActual = 0;
    private PiezaData piezaActual;
    
    
    private void OnEnable()
    {
        if (piezaRepository != null) {
            piezaRepository.CatalogoCargado += OnPiezaCargada;
            piezaRepository.CargaFallida += OnError;
        }    
        
    }
    

    private void OnDisable()
    {
        if (piezaRepository != null) {
            piezaRepository.CatalogoCargado -= OnPiezaCargada;
            piezaRepository.CargaFallida -= OnError;
        }    
    }
    
    

    private void OnPiezaCargada()
    {
        piezas = piezaRepository.ObtenerTodas().ToList(); // asignamos todas las piezas a la lista vacía inicializada arriba
        indiceActual = 0;
        MostrarPieza();
    }

    public void SiguientePieza()
    {
        if (piezas.Count == 0) return;
        if (indiceActual >= piezas.Count -1)
        {
            indiceActual = 0;
        } else
        {
            indiceActual++;
        }
        MostrarPieza();
    }

    public void AnteriorPieza()
    {
        if (piezas.Count == 0) return;
        if (indiceActual <= 0)
        {
            indiceActual = piezas.Count -1;
        } else
        {
            indiceActual--;
        }
        MostrarPieza();
    }

    private void MostrarPieza()
    {
        if (piezas.Count == 0)
        {
            piezaActual = null;
            piezaTexto.text = "No hay piezas cargadas";
            return;
        }
        piezaActual = piezas[indiceActual];
        piezaTexto.text = piezaActual.numeroSerie;
        qrImage.texture = qrGenerator.GenerarTexturaQR(piezaActual.numeroSerie);
        Debug.Log("Pieza actual: " + piezaActual.nombre);
    }

    private void OnError(string error)
    {
        if (piezaTexto != null)
        {
            piezaTexto.text = error;
        }
        Debug.LogError("Ha habido un error: " + error);
    }

    public void ExportarQRactual()
    {
        if (piezaActual != null && qrGenerator != null && !string.IsNullOrWhiteSpace(piezaActual.numeroSerie))
        {
            qrGenerator.ExportarQRAArchivoPNG(piezaActual.numeroSerie);
        }
    }
}
