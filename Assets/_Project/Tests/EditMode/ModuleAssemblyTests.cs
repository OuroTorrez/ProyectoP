using System.Reflection;
using NUnit.Framework;

namespace ProyectoP.Tests.EditMode
{
    public class ModuleAssemblyTests
    {
        [TestCase("Core")]
        [TestCase("Base")]
        [TestCase("Expedition")]
        [TestCase("Combat")]
        [TestCase("Narrative")]
        [TestCase("UI")]
        [TestCase("Audio")]
        public void ModuleAssemblyCanBeLoaded(string module)
        {
            var name = "ProyectoP." + module;
            Assert.That(Assembly.Load(name).GetName().Name, Is.EqualTo(name));
        }
    }
}
