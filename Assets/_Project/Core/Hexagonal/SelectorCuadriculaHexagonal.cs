using System;
using UnityEngine;

namespace ProyectoP.Core.Hexagonal
{
    public sealed class SelectorCuadriculaHexagonal : MonoBehaviour
    {
        [SerializeField] private Camera _camara;
        [SerializeField] private VistaCuadriculaHexagonal _cuadricula;
        private VistaCasillaHexagonal _resaltada;
        private VistaCasillaHexagonal _seleccionada;

        public event Action<CoordenadaHexagonal> CasillaSeleccionada;

        private void Update()
        {
            VistaCasillaHexagonal vista = null;
            if (_camara != null && _cuadricula != null && _camara.pixelRect.Contains(Input.mousePosition))
            {
                Ray rayo = _camara.ScreenPointToRay(Input.mousePosition);
                var plano = new Plane(_cuadricula.transform.forward, _cuadricula.transform.position);
                if (plano.Raycast(rayo, out float distancia))
                {
                    var coordenada = _cuadricula.CoordenadaEnMundo(rayo.GetPoint(distancia));
                    if (coordenada.HasValue) vista = _cuadricula.ObtenerVista(coordenada.Value);
                }
            }

            if (vista != _resaltada)
            {
                if (_resaltada != null) _resaltada.CambiarResaltado(false);
                _resaltada = vista;
                if (_resaltada != null) _resaltada.CambiarResaltado(true);
            }

            if (vista != null && Input.GetMouseButtonDown(0))
            {
                if (_seleccionada != null) _seleccionada.CambiarSeleccion(false);
                _seleccionada = vista;
                _seleccionada.CambiarSeleccion(true);
                Debug.Log($"Casilla seleccionada {vista.Coordenada}", this);
                CasillaSeleccionada?.Invoke(vista.Coordenada);
            }
        }

        private void OnDisable()
        {
            if (_resaltada != null) _resaltada.CambiarResaltado(false);
            if (_seleccionada != null) _seleccionada.CambiarSeleccion(false);
            _resaltada = null;
            _seleccionada = null;
        }
    }
}
