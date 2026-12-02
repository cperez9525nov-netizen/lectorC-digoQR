using System.Linq;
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
        var primeraPieza = piezaRepository.ObtenerTodas().FirstOrDefault();

        if (primeraPieza != null)
        {
            piezaActual = primeraPieza;
            piezaTexto.text = primeraPieza.numeroSerie;
            qrImage.texture = qrGenerator.GenerarTexturaQR(primeraPieza.numeroSerie); // Añadido esta
        }
        else
        {
            piezaActual = null;
            piezaTexto.text = "No hay piezas cargadas.";
        }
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
