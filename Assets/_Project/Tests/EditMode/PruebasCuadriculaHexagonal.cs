using System;
using System.Linq;
using NUnit.Framework;
using ProyectoP.Core.Hexagonal;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProyectoP.Tests.EditMode
{
    public class PruebasCuadriculaHexagonal
    {
        private const string RutaTerrenos = "Assets/_Project/Data/Terrenos/";
        private const string RutaEscena = "Assets/_Project/Scenes/PruebaCuadriculaHexagonal.unity";

        private static TipoTerreno CargarTerreno(string nombre)
        {
            var terreno = AssetDatabase.LoadAssetAtPath<TipoTerreno>(RutaTerrenos + nombre + ".asset");
            Assert.That(terreno, Is.Not.Null, nombre);
            return terreno;
        }

        [Test]
        public void TerrenosConfiguradosTienenIdentificadoresUnicos()
        {
            var terrenos = new[] { CargarTerreno("TerrenoPradera"), CargarTerreno("TerrenoBosque"), CargarTerreno("TerrenoRuina") };
            Assert.That(terrenos.Select(t => t.Identificador).Distinct().Count(), Is.EqualTo(3));
            foreach (var terreno in terrenos)
            {
                Assert.That(terreno.Identificador, Is.Not.Empty);
                Assert.That(terreno.NombreVisible, Is.Not.Empty);
                Assert.That(terreno.CosteMovimiento, Is.GreaterThanOrEqualTo(1));
            }
        }

        [Test]
        public void ConsultaCasillasVecinosYLimites()
        {
            var terreno = CargarTerreno("TerrenoPradera");
            var cuadricula = new CuadriculaHexagonal(10, 10, _ => terreno);
            var centro = new CoordenadaHexagonal(4, 4);
            var esquina = new CoordenadaHexagonal(0, 0);
            var fuera = new CoordenadaHexagonal(-1, 0);
            Assert.That(cuadricula.Cantidad, Is.EqualTo(100));
            Assert.That(cuadricula.EstaDentro(centro), Is.True);
            Assert.That(cuadricula.ObtenerCasilla(centro).Coordenada, Is.EqualTo(centro));
            Assert.That(cuadricula.ObtenerVecinos(centro).Count(), Is.EqualTo(6));
            Assert.That(cuadricula.ObtenerVecinos(esquina).Count(), Is.EqualTo(2));
            Assert.That(cuadricula.EstaDentro(fuera), Is.False);
            Assert.That(cuadricula.ObtenerCasilla(fuera), Is.Null);
            Assert.That(cuadricula.ObtenerVecinos(fuera), Is.Empty);
        }

        [Test]
        public void RechazaDimensionesYTerrenosInvalidos()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new CuadriculaHexagonal(0, 10, _ => null));
            Assert.Throws<ArgumentOutOfRangeException>(() => new CuadriculaHexagonal(10, 0, _ => null));
            Assert.Throws<ArgumentNullException>(() => new CuadriculaHexagonal(1, 1, null));
            Assert.Throws<ArgumentNullException>(() => new CuadriculaHexagonal(1, 1, _ => null));
        }

        [Test]
        public void EscenaGeneraCienCasillasConTresTerrenos()
        {
            var escena = EditorSceneManager.OpenScene(RutaEscena, OpenSceneMode.Additive);
            try
            {
                var generador = escena.GetRootGameObjects()
                    .SelectMany(raiz => raiz.GetComponentsInChildren<GeneradorCuadriculaHexagonal>(true)).Single();
                generador.Generar();
                var cuadricula = generador.CuadriculaActual;
                Assert.That(cuadricula, Is.Not.Null);
                Assert.That(cuadricula.Cantidad, Is.EqualTo(100));
                var terrenos = Enumerable.Range(0, 100)
                    .Select(i => cuadricula.ObtenerCasilla(new CoordenadaHexagonal(i % 10, i / 10)).Terreno);
                Assert.That(terrenos.Distinct().Count(), Is.EqualTo(3));
            }
            finally
            {
                EditorSceneManager.CloseScene(escena, true);
            }
        }
    }
}
