using System.Collections.Generic;
using UnityEngine;

namespace ProyectoP.Core.Hexagonal
{
    public sealed class VistaCuadriculaHexagonal : MonoBehaviour
    {
        [SerializeField] private GeneradorCuadriculaHexagonal _generador;
        [SerializeField] private VistaCasillaHexagonal _prefab;
        [SerializeField] private Sprite _spriteProvisional;
        private readonly Dictionary<CoordenadaHexagonal, VistaCasillaHexagonal> _vistas = new();

        private void Start() => Construir();

        public void Construir()
        {
            if (_vistas.Count > 0) return;
            if (_generador == null || _generador.CuadriculaActual == null || _prefab == null || _spriteProvisional == null)
            {
                Debug.LogError("Asigna el generador, el prefab y el sprite provisional.", this);
                return;
            }

            var cuadricula = _generador.CuadriculaActual;
            for (int r = 0; r < cuadricula.Alto; r++)
            for (int q = 0; q < cuadricula.Ancho; q++)
            {
                var coordenada = new CoordenadaHexagonal(q, r);
                var vista = Instantiate(_prefab, transform);
                vista.transform.localPosition = MetricasHexagonales.APosicionMundo(coordenada);
                vista.Inicializar(cuadricula.ObtenerCasilla(coordenada), _spriteProvisional);
                _vistas.Add(coordenada, vista);
            }
        }

        public VistaCasillaHexagonal ObtenerVista(CoordenadaHexagonal coordenada)
        {
            return _vistas.TryGetValue(coordenada, out var vista) ? vista : null;
        }

        public CoordenadaHexagonal? CoordenadaEnMundo(Vector3 posicion)
        {
            if (_generador == null || _generador.CuadriculaActual == null) return null;
            Vector3 local = transform.InverseTransformPoint(posicion);
            var coordenada = MetricasHexagonales.DesdePosicionMundo(local);
            return _generador.CuadriculaActual.EstaDentro(coordenada) ? coordenada : null;
        }
    }
}
