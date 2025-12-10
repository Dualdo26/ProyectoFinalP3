using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
namespace PruebaSelenium
{
    public class PruebasDeInterfaz : IDisposable
    {
        private readonly IWebDriver _driver;

        public PruebasDeInterfaz()
        {
            _driver = new ChromeDriver();
        }

        [Fact]
        public void CrearCategoria_DeberiaGuardarYAparecerEnTabla()
        {
            
            string urlBase = "https://localhost:7068";
            _driver.Navigate().GoToUrl($"{urlBase}/Categoria/Create");

            Thread.Sleep(2000);

           
            var inputNombre = _driver.FindElement(By.Name("Nombre"));
            inputNombre.SendKeys("Categoria Selenium");

            Thread.Sleep(2000);

            var inputDesc = _driver.FindElement(By.Name("Descripcion"));
            inputDesc.SendKeys("Creada automáticamente por un robot ");

            Thread.Sleep(2000);

            var botonGuardar = _driver.FindElement(By.CssSelector("button[type='submit']"));
            botonGuardar.Click();

            Thread.Sleep(2000);

            
            bool existe = _driver.PageSource.Contains("Categoria Selenium");

            Assert.True(existe, "La categoría creada no aparece en la lista.");
        }
        [Fact]
        public void CrearGasto_DeberiaGuardarCorrectamente()
        {
            
            string urlBase = "https://localhost:7068"; 
            _driver.Navigate().GoToUrl($"{urlBase}/Gasto/Create");
            Thread.Sleep(1000);

            _driver.FindElement(By.Name("Monto")).SendKeys("5000");
            _driver.FindElement(By.Name("Descripcion")).SendKeys("Prueba Selenium Gasto");

            var selectElement = _driver.FindElement(By.Name("CategoriaId"));
            var select = new SelectElement(selectElement);

           
            select.SelectByIndex(1);
            Thread.Sleep(1000);

            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();
            Thread.Sleep(2000);

            bool existe = _driver.PageSource.Contains("Prueba Selenium Gasto");
            Assert.True(existe, "El gasto no aparece en la tabla.");
        }

        [Fact]
        public void AlertaPresupuesto_DeberiaPonerseRoja_SiGastoMucho()
        {
            string urlBase = "https://localhost:7068"; 
            _driver.Navigate().GoToUrl($"{urlBase}/Gasto");
            Thread.Sleep(1000);

            var inputPresupuesto = _driver.FindElement(By.Name("monto"));
            inputPresupuesto.Clear(); // Borramos lo que haya
            inputPresupuesto.SendKeys("100");

            
            _driver.FindElement(By.XPath("//button[contains(text(),'Actualizar')]")).Click();
            Thread.Sleep(1000);

            
            _driver.Navigate().GoToUrl($"{urlBase}/Gasto/Create");

            _driver.FindElement(By.Name("Monto")).SendKeys("500");
            _driver.FindElement(By.Name("Descripcion")).SendKeys("Gasto Excesivo");
            new SelectElement(_driver.FindElement(By.Name("CategoriaId"))).SelectByIndex(1);

            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();
            Thread.Sleep(2000);

            
            var tarjetaAlerta = _driver.FindElement(By.ClassName("bg-danger"));

            Assert.NotNull(tarjetaAlerta); 
        }

        public void Dispose()
        {
            _driver.Quit();
            _driver.Dispose();
        }
    }
}