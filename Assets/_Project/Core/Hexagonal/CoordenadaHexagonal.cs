using System;
using System.Collections.Generic;

namespace ProyectoP.Core.Hexagonal
{
    [Serializable]
    public readonly struct CoordenadaHexagonal : IEquatable<CoordenadaHexagonal>
    {
        private static readonly CoordenadaHexagonal[] Direcciones =
        {
            new(1, 0), new(1, -1), new(0, -1),
            new(-1, 0), new(-1, 1), new(0, 1)
        };

        public int Q { get; }
        public int R { get; }

        public CoordenadaHexagonal(int q, int r)
        {
            Q = q;
            R = r;
        }

        public CoordenadaHexagonal ObtenerVecino(int direccion)
        {
            if (direccion < 0 || direccion >= Direcciones.Length)
                throw new ArgumentOutOfRangeException(nameof(direccion));

            return this + Direcciones[direccion];
        }

        public IEnumerable<CoordenadaHexagonal> ObtenerVecinos()
        {
            foreach (var direccion in Direcciones)
                yield return this + direccion;
        }

        public int DistanciaA(CoordenadaHexagonal otra)
        {
            long diferenciaQ = (long)Q - otra.Q;
            long diferenciaR = (long)R - otra.R;
            return checked((int)((Math.Abs(diferenciaQ) + Math.Abs(diferenciaR)
                + Math.Abs(diferenciaQ + diferenciaR)) / 2));
        }

        public bool Equals(CoordenadaHexagonal otra) => Q == otra.Q && R == otra.R;
        public override bool Equals(object objeto) => objeto is CoordenadaHexagonal otra && Equals(otra);
        public override int GetHashCode() => HashCode.Combine(Q, R);
        public override string ToString() => $"({Q}, {R})";

        public static CoordenadaHexagonal operator +(CoordenadaHexagonal a, CoordenadaHexagonal b)
            => new(a.Q + b.Q, a.R + b.R);

        public static CoordenadaHexagonal operator -(CoordenadaHexagonal a, CoordenadaHexagonal b)
            => new(a.Q - b.Q, a.R - b.R);

        public static bool operator ==(CoordenadaHexagonal a, CoordenadaHexagonal b) => a.Equals(b);
        public static bool operator !=(CoordenadaHexagonal a, CoordenadaHexagonal b) => !a.Equals(b);
    }
}
