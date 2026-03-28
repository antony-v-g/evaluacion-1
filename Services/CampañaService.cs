using PortalCampanas.Models;

namespace PortalCampanas.Services
{
    public static class CampanaService
    {
        private static List<Campaña> _campanas = new List<Campaña>
        {
            new Campaña { Id=1, Nombre="Promo Electro", Categoria="Electro", Estado="Vigente", FechaInicio=DateTime.Now.AddDays(-5), FechaFin=DateTime.Now.AddDays(5), DescuentoPct=15, Canal="Web", Descripcion="Descuento en electrodomésticos" },
            new Campaña { Id=2, Nombre="Moda Verano", Categoria="Moda", Estado="Próxima", FechaInicio=DateTime.Now.AddDays(10), FechaFin=DateTime.Now.AddDays(20), DescuentoPct=20, Canal="App", Descripcion="Colección verano 2026" },
            new Campaña { Id=3, Nombre="Tecnología Outlet", Categoria="Tecnología", Estado="Finalizada", FechaInicio=DateTime.Now.AddDays(-20), FechaFin=DateTime.Now.AddDays(-10), DescuentoPct=30, Canal="Tienda", Descripcion="Ofertas en laptops y celulares" }
        };

        public static List<Campaña> ObtenerCampanas() => _campanas;

        public static Campaña? ObtenerPorId(int id) => _campanas.FirstOrDefault(c => c.Id == id);
    }
}
