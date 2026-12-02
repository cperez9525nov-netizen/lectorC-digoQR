using System;
using TMPro;
using UnityEngine;

public class AppManager : MonoBehaviour
{
    
    [SerializeField] private QRScannerController qrsScannerController;
    [SerializeField] private PiezaRepository _piezaRepository;
    [SerializeField] private TextMeshProUGUI nameText;
    
    void OnEnable() // En este método nos suscribimos a eventos
    {
        qrsScannerController.OnQRDetected += HandleQRDetected;
    }

    void OnDisable()
    {
        qrsScannerController.OnQRDetected -= HandleQRDetected;
    }

    private void HandleQRDetected (string numeroSerie)
    {
        Debug.Log($"[AppManager] QR Code detected: {numeroSerie}");
        // Aquí puedes agregar la lógica para manejar el código QR detectado
        var pieza = _piezaRepository.BuscarPorNumeroSerie(numeroSerie);
        if (pieza != null)
        {
            nameText.text = pieza.nombre;
        }
    }
    
}
