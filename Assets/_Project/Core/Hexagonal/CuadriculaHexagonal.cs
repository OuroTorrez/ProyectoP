using System;
using System.Collections.Generic;

namespace ProyectoP.Core.Hexagonal
{
    public sealed class CuadriculaHexagonal
    {
        private readonly Dictionary<CoordenadaHexagonal, CasillaHexagonal> _casillas = new();

        public int Ancho { get; }
        public int Alto { get; }
        public int Cantidad => _casillas.Count;

        // El rectángulo se expresa en ejes axiales, con q y r desde cero.
        public CuadriculaHexagonal(int ancho, int alto, Func<CoordenadaHexagonal, TipoTerreno> elegirTerreno)
        {
            if (ancho <= 0) throw new ArgumentOutOfRangeException(nameof(ancho));
            if (alto <= 0) throw new ArgumentOutOfRangeException(nameof(alto));
            if (elegirTerreno == null) throw new ArgumentNullException(nameof(elegirTerreno));

            Ancho = ancho;
            Alto = alto;
            for (int r = 0; r < alto; r++)
            for (int q = 0; q < ancho; q++)
            {
                var coordenada = new CoordenadaHexagonal(q, r);
                _casillas.Add(coordenada, new CasillaHexagonal(coordenada, elegirTerreno(coordenada)));
            }
        }

        public bool EstaDentro(CoordenadaHexagonal coordenada) => _casillas.ContainsKey(coordenada);

        // Devuelve null cuando la coordenada queda fuera de la cuadrícula.
        public CasillaHexagonal ObtenerCasilla(CoordenadaHexagonal coordenada)
        {
            return _casillas.TryGetValue(coordenada, out var casilla) ? casilla : null;
        }

        public IEnumerable<CasillaHexagonal> ObtenerVecinos(CoordenadaHexagonal coordenada)
        {
            if (!EstaDentro(coordenada)) yield break;
            foreach (var vecina in coordenada.ObtenerVecinos())
                if (_casillas.TryGetValue(vecina, out var casilla))
                    yield return casilla;
        }
    }
}
