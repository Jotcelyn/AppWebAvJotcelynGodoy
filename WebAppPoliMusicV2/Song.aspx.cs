using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebAppPoliMusicV2
{
    public partial class Song : System.Web.UI.Page
    {
        string strConnString = ConfigurationManager.ConnectionStrings["BDD_PoliMusicConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                // Verificar sesión activa
                if (Session[Util.Constants.USER] != null)
                {
                    Entities.User currentUser = (Entities.User)Session[Util.Constants.USER];
                    lblUsername.Text = currentUser.UserName;
                }
                else if (User.Identity.IsAuthenticated)
                {
                    lblUsername.Text = User.Identity.Name;
                }

                LoadSongs();
            }
        }

        private void LoadSongs()
        {
            DataTable dtSongs = new BLL.Song(strConnString).Read();
            gvSongs.DataSource = dtSongs;
            gvSongs.DataBind();
        }

        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            FormsAuthentication.SignOut();
            Response.Redirect("Login.aspx", true);
        }
    }

}