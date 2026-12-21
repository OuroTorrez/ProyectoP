using UnityEngine;

namespace ProyectoP.Core.Hexagonal
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class VistaCasillaHexagonal : MonoBehaviour
    {
        private SpriteRenderer _renderizador;
        private Color _colorBase;
        private bool _resaltada;
        private bool _seleccionada;

        public CoordenadaHexagonal Coordenada { get; private set; }

        public void Inicializar(CasillaHexagonal casilla, Sprite spriteProvisional)
        {
            _renderizador = GetComponent<SpriteRenderer>();
            Coordenada = casilla.Coordenada;
            _renderizador.sprite = casilla.Terreno.Sprite != null ? casilla.Terreno.Sprite : spriteProvisional;
            _colorBase = casilla.Terreno.Sprite != null ? Color.white : casilla.Terreno.ColorProvisional;
            _renderizador.sortingOrder = Mathf.RoundToInt(-transform.position.y * 100f);
            ActualizarColor();
        }

        public void CambiarResaltado(bool resaltada)
        {
            _resaltada = resaltada;
            ActualizarColor();
        }

        public void CambiarSeleccion(bool seleccionada)
        {
            _seleccionada = seleccionada;
            ActualizarColor();
        }

        private void ActualizarColor()
        {
            if (_renderizador == null) return;
            _renderizador.color = _seleccionada ? Color.Lerp(_colorBase, Color.yellow, 0.55f)
                : _resaltada ? Color.Lerp(_colorBase, Color.cyan, 0.45f) : _colorBase;
        }
    }
}
