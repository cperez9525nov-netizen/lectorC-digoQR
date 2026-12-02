using System;
using Unity.Collections;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using ZXing;
using ZXing.Common;

public class QRScannerController : MonoBehaviour
{
    [Header("Dependencias AR")]
    [SerializeField] private ARCameraManager arCameraManager;

    [Header("Configuración de Escaneo")]
    [SerializeField] private float scanInterval = 0.25f;

    public event Action<string> OnQRDetected;

    private IBarcodeReader barcodeReader;
    private float timer;
    private bool isScanning = true;
    private string lastScannedCode = string.Empty;

    private void Awake()
    {
        // Inicializamos el lector restringido a QR y con rotación automática
        barcodeReader = new BarcodeReader // nuevo lector de códigos
        {
            AutoRotate = true,
            Options = new DecodingOptions
            {
                TryHarder = false,
                PossibleFormats = new[] { BarcodeFormat.QR_CODE } // con ésta línea, acpeta códigos QR
            }
        };
    }

    private void OnEnable()
    {
        if (arCameraManager != null)
            arCameraManager.frameReceived += OnCameraFrameReceived;
    }

    private void OnDisable()
    {
        if (arCameraManager != null)
            arCameraManager.frameReceived -= OnCameraFrameReceived;
    }

    private void OnCameraFrameReceived(ARCameraFrameEventArgs eventArgs)
    {
        if (!isScanning) return;

        // Control de frecuencia (Throttling)
        timer += Time.deltaTime;
        if (timer < scanInterval) return;
        timer = 0f;

        // out permite que se devuelva información a través de un parámetro
        if (!arCameraManager.TryAcquireLatestCpuImage(out XRCpuImage image))
            return;

        // El bloque 'using' garantiza que image.Dispose() se ejecute siempre
        using (image) // Este método using asegura que el image.Dispose() se ejecute siempre
        {
            ProcessImage(image);
        }
    }

    private void ProcessImage(XRCpuImage image)
    {
        var conversionParams = new XRCpuImage.ConversionParams
        {
            inputRect = new RectInt(0, 0, image.width, image.height),
            outputDimensions = new Vector2Int(image.width / 2, image.height / 2),
            outputFormat = TextureFormat.RGBA32,
            transformation = XRCpuImage.Transformation.None
        };

        int size = image.GetConvertedDataSize(conversionParams);
        
        // Reservamos buffer temporal y lo liberamos al terminar el bloque
        using var buffer = new NativeArray<byte>(size, Allocator.Temp);
        image.Convert(conversionParams, buffer);

        // Decodificación con ZXing
        var result = barcodeReader.Decode(
            buffer.ToArray(),
            conversionParams.outputDimensions.x,
            conversionParams.outputDimensions.y,
            RGBLuminanceSource.BitmapFormat.RGBA32
        );

        if (result != null && !string.IsNullOrEmpty(result.Text))
        {
            string detectedCode = result.Text.Trim();

            // Evitamos disparar el evento en bucle si sigue apuntando al mismo QR
            if (detectedCode != lastScannedCode)
            {
                lastScannedCode = detectedCode;
                OnQRDetected?.Invoke(detectedCode);
            }
        }
    }

    public void SetScanning(bool active)
    {
        isScanning = active;
        if (active)
        {
            lastScannedCode = string.Empty; // Permite volver a escanear el mismo código si se cierra la ficha
        }
    }
}