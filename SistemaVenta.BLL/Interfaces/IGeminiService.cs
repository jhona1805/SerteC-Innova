using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaVenta.BLL.Interfaces
{
    public interface IGeminiService
    {
        Task<string> GenerarRespuestaAsync(string prompt);
        Task<string> AnalizarVentasAsync(string datosVentas);
        Task<string> GenerarDescripcionProductoAsync(string nombreProducto, string caracteristicas);
        Task<string> SugerirProductosAsync(string categoriaActual);
    }
}