using UnityEngine;

namespace ProyectoP.Core.Hexagonal
{
    public sealed class CasillaHexagonal
    {
        public CoordenadaHexagonal Coordenada { get; }
        public TipoTerreno Terreno { get; }
        public GameObject EdificioOcupante { get; set; }
        public GameObject UnidadOcupante { get; set; }

        public CasillaHexagonal(CoordenadaHexagonal coordenada, TipoTerreno terreno)
        {
            if (terreno == null) throw new System.ArgumentNullException(nameof(terreno));
            Coordenada = coordenada;
            Terreno = terreno;
        }
    }
}
