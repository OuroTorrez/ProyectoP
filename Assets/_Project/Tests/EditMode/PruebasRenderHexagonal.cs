using System.Linq;
using NUnit.Framework;
using ProyectoP.Core.Hexagonal;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProyectoP.Tests.EditMode
{
    public class PruebasRenderHexagonal
    {
        [Test]
        public void SpriteProvisionalRespetaLasMetricas()
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Project/Art/HexagonoProvisional.png");
            Assert.That(sprite, Is.Not.Null);
            Assert.That(sprite.rect.size, Is.EqualTo(new Vector2(112, 64)));
            Assert.That(sprite.pixelsPerUnit, Is.EqualTo(64));
            Assert.That(sprite.bounds.size.y, Is.EqualTo(1f).Within(0.001f));
            Assert.That(sprite.pivot, Is.EqualTo(new Vector2(56, 32)));
        }

        [Test]
        public void EscenaTieneReferenciasYSeleccionaCentros()
        {
            var escena = EditorSceneManager.OpenScene("Assets/_Project/Scenes/PruebaRenderHexagonal.unity", OpenSceneMode.Additive);
            try
            {
                var objetos = escena.GetRootGameObjects();
                var vista = objetos.SelectMany(o => o.GetComponentsInChildren<VistaCuadriculaHexagonal>()).Single();
                var generador = objetos.SelectMany(o => o.GetComponentsInChildren<GeneradorCuadriculaHexagonal>()).Single();
                var selector = objetos.SelectMany(o => o.GetComponentsInChildren<SelectorCuadriculaHexagonal>()).Single();
                var datosVista = new SerializedObject(vista);
                Assert.That(datosVista.FindProperty("_prefab").objectReferenceValue, Is.Not.Null);
                Assert.That(datosVista.FindProperty("_spriteProvisional").objectReferenceValue, Is.Not.Null);
                Assert.That(new SerializedObject(selector).FindProperty("_camara").objectReferenceValue, Is.Not.Null);
                generador.Generar();
                vista.Construir();
                vista.Construir();
                Assert.That(vista.GetComponentsInChildren<VistaCasillaHexagonal>().Length, Is.EqualTo(100));
                for (int r = 0; r < 10; r++)
                for (int q = 0; q < 10; q++)
                {
                    var coordenada = new CoordenadaHexagonal(q, r);
                    var posicion = vista.transform.TransformPoint(MetricasHexagonales.APosicionMundo(coordenada));
                    Assert.That(vista.CoordenadaEnMundo(posicion), Is.EqualTo(coordenada));
                    var casilla = vista.ObtenerVista(coordenada);
                    Assert.That(casilla.GetComponent<SpriteRenderer>().sortingOrder,
                        Is.EqualTo(Mathf.RoundToInt(-posicion.y * 100f)));
                }
                var fuera = vista.transform.TransformPoint(MetricasHexagonales.APosicionMundo(new CoordenadaHexagonal(-1, 0)));
                Assert.That(vista.CoordenadaEnMundo(fuera), Is.Null);
            }
            finally
            {
                EditorSceneManager.CloseScene(escena, true);
            }
        }
    }
}
