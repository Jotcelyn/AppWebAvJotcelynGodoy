using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebAppPoliMusicV3
{
    public partial class Song : System.Web.UI.Page
    {
        private readonly string strConnString = ConfigurationManager.ConnectionStrings["BDD_PoliMusicConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Cargar datos del usuario logueado desde la sesión
                if (Session[EntityLayer.PoliMusicV3.Util.Constants.USER] != null)
                {
                    EntityLayer.PoliMusicV3.User currentUser = (EntityLayer.PoliMusicV3.User)Session[EntityLayer.PoliMusicV3.Util.Constants.USER];
                    lblUserName.Text = currentUser.UserName;
                }
                else
                {
                    // Nombre por defecto si la sesión no contiene el usuario
                    lblUserName.Text = Context.User.Identity.Name;
                }

                LoadSongs();
            }
        }

        private void LoadSongs()
        {
            try
            {
                DataTable dtSongs = new BLL.PoliMusicV3.Song(strConnString).Read();
                if (dtSongs != null && dtSongs.Rows.Count > 0)
                {
                    gvSongs.DataSource = dtSongs;
                    gvSongs.DataBind();
                }
                else
                {
                    lblMessage.Text = "No se encontraron canciones disponibles.";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error al cargar la lista de canciones: " + ex.Message;
            }
        }

        protected void gvSongs_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Lógica adicional opcional por fila si se requiere formatear algún control
            }
        }
    }
}