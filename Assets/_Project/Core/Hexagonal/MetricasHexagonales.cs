using System;
using UnityEngine;

namespace ProyectoP.Core.Hexagonal
{
    public static class MetricasHexagonales
    {
        // Hexágonos con vértice superior y compresión vertical para la vista 2D.
        public const float RadioPredeterminado = 1f;
        public const float EscalaVerticalPredeterminada = 0.5f;

        public static Vector2 APosicionMundo(CoordenadaHexagonal coordenada,
            float radio = RadioPredeterminado, float escalaVertical = EscalaVerticalPredeterminada)
        {
            ValidarMedidas(radio, escalaVertical);
            float x = Mathf.Sqrt(3f) * (coordenada.Q + coordenada.R * 0.5f);
            float y = 1.5f * coordenada.R;
            return new Vector2(x * radio, y * radio * escalaVertical);
        }

        public static CoordenadaHexagonal DesdePosicionMundo(Vector2 posicion,
            float radio = RadioPredeterminado, float escalaVertical = EscalaVerticalPredeterminada)
        {
            ValidarMedidas(radio, escalaVertical);
            float x = posicion.x / radio;
            float y = posicion.y / (radio * escalaVertical);
            float q = Mathf.Sqrt(3f) / 3f * x - y / 3f;
            float r = 2f / 3f * y;
            float s = -q - r;

            int qRedondeada = Mathf.RoundToInt(q);
            int rRedondeada = Mathf.RoundToInt(r);
            int sRedondeada = Mathf.RoundToInt(s);
            float errorQ = Mathf.Abs(qRedondeada - q);
            float errorR = Mathf.Abs(rRedondeada - r);
            float errorS = Mathf.Abs(sRedondeada - s);

            // Corrige el eje con mayor error para conservar q + r + s = 0.
            if (errorQ > errorR && errorQ > errorS)
                qRedondeada = -rRedondeada - sRedondeada;
            else if (errorR > errorS)
                rRedondeada = -qRedondeada - sRedondeada;

            return new CoordenadaHexagonal(qRedondeada, rRedondeada);
        }

        private static void ValidarMedidas(float radio, float escalaVertical)
        {
            if (radio <= 0f || float.IsNaN(radio) || float.IsInfinity(radio))
                throw new ArgumentOutOfRangeException(nameof(radio));
            if (escalaVertical <= 0f || float.IsNaN(escalaVertical) || float.IsInfinity(escalaVertical))
                throw new ArgumentOutOfRangeException(nameof(escalaVertical));
        }
    }
}
