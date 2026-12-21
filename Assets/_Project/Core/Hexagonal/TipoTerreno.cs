using System;
using UnityEngine;

namespace ProyectoP.Core.Hexagonal
{
    [Serializable]
    public struct ModificadorTerreno
    {
        [SerializeField] private string _identificador;
        [SerializeField] private float _valor;

        public string Identificador => _identificador;
        public float Valor => _valor;
    }

    [CreateAssetMenu(fileName = "TipoTerreno", menuName = "ProyectoP/Hexagonal/Tipo de terreno")]
    public sealed class TipoTerreno : ScriptableObject
    {
        [SerializeField] private string _identificador;
        [SerializeField] private string _nombreVisible;
        [SerializeField] private Color _colorProvisional = Color.white;
        [SerializeField] private Sprite _sprite;
        [SerializeField, Min(1)] private int _costeMovimiento = 1;
        [SerializeField] private bool _transitable = true;
        [SerializeField] private ModificadorTerreno[] _modificadores = Array.Empty<ModificadorTerreno>();

        public string Identificador => _identificador;
        public string NombreVisible => _nombreVisible;
        public Color ColorProvisional => _colorProvisional;
        public Sprite Sprite => _sprite;
        public int CosteMovimiento => _costeMovimiento;
        public bool Transitable => _transitable;
        public System.Collections.Generic.IReadOnlyList<ModificadorTerreno> Modificadores => _modificadores;
    }
}
