using System;
using System.Collections.Generic;
[Serializable]
public class CatalogoPiezas
{
    public List<PiezaData> piezas;
}
[Serializable]
public class PiezaData
{
    public string numeroSerie;
    public string nombre;
    public string modeloVehiculo;
    public string descripcion;
    public string manipulacion;
    public string limpieza;
    public string ubicacion;
    public bool peligrosidad;
    public string rutaImagen;
    public string urlVideo;
}
