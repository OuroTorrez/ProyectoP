using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using ProyectoP.Core.Hexagonal;
using UnityEngine;

namespace ProyectoP.Tests.EditMode
{
    public class PruebasCoordenadasHexagonales
    {
        [Test]
        public void TieneSeisVecinosUnicosAUnaUnidad()
        {
            var origen = new CoordenadaHexagonal(2, -3);
            var vecinos = origen.ObtenerVecinos().ToArray();
            Assert.That(vecinos.Distinct().Count(), Is.EqualTo(6));
            foreach (var vecino in vecinos)
            {
                Assert.That(origen.DistanciaA(vecino), Is.EqualTo(1));
                Assert.That(vecino.ObtenerVecinos(), Does.Contain(origen));
            }
        }

        [TestCase(0, 0, 0)]
        [TestCase(3, -2, 3)]
        [TestCase(-2, -3, 5)]
        [TestCase(2, 3, 5)]
        public void CalculaDistanciaDesdeOrigen(int q, int r, int distancia)
        {
            var origen = new CoordenadaHexagonal(0, 0);
            var destino = new CoordenadaHexagonal(q, r);
            Assert.That(origen.DistanciaA(destino), Is.EqualTo(distancia));
            Assert.That(destino.DistanciaA(origen), Is.EqualTo(distancia));
        }

        [Test]
        public void SumaRestaEIgualdadFuncionanEnDiccionario()
        {
            var a = new CoordenadaHexagonal(2, -1);
            var b = new CoordenadaHexagonal(-3, 4);
            Assert.That((a + b) - b, Is.EqualTo(a));
            var valores = new Dictionary<CoordenadaHexagonal, int> { [a] = 7 };
            Assert.That(valores[new CoordenadaHexagonal(2, -1)], Is.EqualTo(7));
            Assert.That(a != b, Is.True);
        }

        [TestCase(1f, 0.5f)]
        [TestCase(2.5f, 0.577f)]
        [TestCase(1f, 1f)]
        public void ConvierteMundoYAxialEnAmbosSentidos(float radio, float escala)
        {
            for (int q = -8; q <= 8; q++)
            for (int r = -8; r <= 8; r++)
            {
                var coordenada = new CoordenadaHexagonal(q, r);
                var posicion = MetricasHexagonales.APosicionMundo(coordenada, radio, escala);
                var recuperada = MetricasHexagonales.DesdePosicionMundo(posicion, radio, escala);
                Assert.That(recuperada, Is.EqualTo(coordenada));
                var posicionRecuperada = MetricasHexagonales.APosicionMundo(recuperada, radio, escala);
                Assert.That(Vector2.Distance(posicion, posicionRecuperada), Is.LessThan(0.0001f));
            }
        }

        [Test]
        public void SeleccionaLaCeldaMasCercana()
        {
            var centro = MetricasHexagonales.APosicionMundo(new CoordenadaHexagonal(1, -1));
            var desplazamiento = new Vector2(0.05f, 0.02f);
            Assert.That(MetricasHexagonales.DesdePosicionMundo(centro + desplazamiento),
                Is.EqualTo(new CoordenadaHexagonal(1, -1)));
        }

        [Test]
        public void RechazaMedidasInvalidasYDireccionesFueraDeRango()
        {
            var origen = new CoordenadaHexagonal(0, 0);
            Assert.Throws<ArgumentOutOfRangeException>(() => origen.ObtenerVecino(6));
            Assert.Throws<ArgumentOutOfRangeException>(() => origen.ObtenerVecino(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => MetricasHexagonales.APosicionMundo(origen, 0f));
            Assert.Throws<ArgumentOutOfRangeException>(() => MetricasHexagonales.DesdePosicionMundo(Vector2.zero, 1f, 0f));
        }
    }
}
