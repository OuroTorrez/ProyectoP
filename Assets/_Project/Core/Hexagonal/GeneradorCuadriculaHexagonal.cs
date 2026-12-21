using UnityEngine;

namespace ProyectoP.Core.Hexagonal
{
    public sealed class GeneradorCuadriculaHexagonal : MonoBehaviour
    {
        [SerializeField, Min(1)] private int _ancho = 10;
        [SerializeField, Min(1)] private int _alto = 10;
        [SerializeField] private TipoTerreno[] _terrenos;

        public CuadriculaHexagonal CuadriculaActual { get; private set; }

        private void Awake() => Generar();

        [ContextMenu("Generar cuadrícula de prueba")]
        public void Generar()
        {
            if (_terrenos == null || _terrenos.Length == 0)
            {
                Debug.LogError("Asigna al menos un tipo de terreno.", this);
                return;
            }

            foreach (var terreno in _terrenos)
                if (terreno == null)
                {
                    Debug.LogError("La lista de terrenos contiene una referencia vacía.", this);
                    return;
                }

            if (_ancho <= 0 || _alto <= 0)
            {
                Debug.LogError("El ancho y el alto deben ser positivos.", this);
                return;
            }

            CuadriculaActual = new CuadriculaHexagonal(_ancho, _alto,
                coordenada => _terrenos[(coordenada.Q + coordenada.R) % _terrenos.Length]);
            Debug.Log($"Cuadrícula generada con {CuadriculaActual.Cantidad} casillas.", this);
        }
    }
}
