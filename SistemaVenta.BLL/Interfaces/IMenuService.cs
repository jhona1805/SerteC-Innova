using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SistemaVenta.Entity;

namespace SistemaVenta.BLL.Interfaces
{
    public interface IMenuService
    {
        Task<List<Menu>> ObtenerMenus(int idUsuario);
        //para que no ingresne por linck jejeje XD los roles
        Task<bool>TienePermisoMenu(int idUsuario,string controlador,string accion );
    }
}
