using System.IO;
using UnityEngine;
using ZXing;
using ZXing.QrCode;
public class QRGenerator : MonoBehaviour
{
    public Texture2D GenerarTexturaQR(string textoCodificar, int ancho = 256, int alto
        = 256)
    {
        BarcodeWriter writer = new BarcodeWriter
        {
            Format = BarcodeFormat.QR_CODE,
            Options = new QrCodeEncodingOptions
            {
                Height = alto,
                Width = ancho,
                Margin = 4
            }
        };
        Color32[] pixeles = writer.Write(textoCodificar);
        Texture2D texturaQR = new Texture2D(ancho, alto);
        texturaQR.filterMode = FilterMode.Point;
        texturaQR.SetPixels32(pixeles);
        texturaQR.Apply();
        return texturaQR;
    }
    public string CarpetaSalida => Path.Combine(Application.persistentDataPath,
        "QRs_Generados");
    public void ExportarQRAArchivoPNG(string numeroSerie){
        if (string.IsNullOrWhiteSpace(numeroSerie) ||
            numeroSerie.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
            numeroSerie == "." || numeroSerie == ".." ||
            numeroSerie.EndsWith(".") || numeroSerie.EndsWith(" "))
            throw new System.ArgumentException("El número de serie no es válido como nombre de archivo.", nameof(numeroSerie));
        
        // Comprobamos aquí si existe el archivo o no
        string rutaDelArchivo = Path.Combine(CarpetaSalida, $"{numeroSerie}.png");
        if (File.Exists(rutaDelArchivo))
        {
            Debug.LogWarning("El archivo ya existe: {rutaDelArchivo}");
        }
        
        Texture2D tex = GenerarTexturaQR(numeroSerie);
        try
        {
            byte[] bytesPNG = tex.EncodeToPNG();
            Directory.CreateDirectory(CarpetaSalida);
            string rutaArchivo = Path.Combine(CarpetaSalida, $"{numeroSerie}.png");
            File.WriteAllBytes(rutaArchivo, bytesPNG);
            Debug.Log($"[QRGenerator] Etiqueta QR exportada en: {rutaArchivo}");
        }
        finally
        {
            Destroy(tex);
        }
    }
}
