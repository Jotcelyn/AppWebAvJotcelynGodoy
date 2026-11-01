<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Song.aspx.cs" Inherits="WebAppPoliMusicV2.Song" %>


<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>PoliMusic - Canciones</title>
    <style type="text/css">
        body {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background-color: #F4F0F8;
            color: #333333;
            margin: 0;
            padding: 20px;
        }

        .header-container {
            display: flex;
            justify-content: space-between;
            align-items: center;
            background: linear-gradient(135deg, #6B4C9A, #8A68BF);
            padding: 15px 25px;
            border-radius: 10px;
            box-shadow: 0px 4px 10px rgba(0, 0, 0, 0.15);
            color: #FFFFFF;
            border-bottom: 3px solid #D4AF37;
        }

        .user-info {
            font-size: 1.2em;
            font-weight: 600;
        }

        .user-info span {
            color: #FFD700;
        }

        .btn-logout {
            color: #FFFFFF;
            background-color: #D4AF37;
            padding: 8px 16px;
            text-decoration: none;
            border-radius: 5px;
            font-weight: bold;
            transition: background 0.3s ease;
        }

        .btn-logout:hover {
            background-color: #AA820A;
            color: #FFFFFF;
        }

        .content-container {
            margin-top: 30px;
            background-color: #FFFFFF;
            padding: 25px;
            border-radius: 10px;
            box-shadow: 0px 4px 8px rgba(107, 76, 154, 0.1);
            border: 1px solid #E6D9F2;
        }

        h2 {
            color: #5A3D83;
            border-bottom: 2px solid #D4AF37;
            padding-bottom: 8px;
            margin-top: 0;
        }

        .grid-songs {
            width: 100%;
            border-collapse: collapse;
            margin-top: 15px;
            font-size: 0.95em;
        }

        .grid-songs th {
            background-color: #6B4C9A;
            color: #FFD700;
            padding: 12px;
            text-align: left;
            border-bottom: 2px solid #D4AF37;
        }

        .grid-songs td {
            padding: 10px;
            border-bottom: 1px solid #E6D9F2;
        }

        .grid-songs tr:nth-child(even) {
            background-color: #F9F6FC;
        }

        .grid-songs tr:hover {
            background-color: #EFE6F7;
        }

        audio {
            height: 35px;
            outline: none;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="header-container">
            <div class="user-info">
                Welcome, <asp:Label ID="lblUsername" runat="server" Text="Usuario"></asp:Label> 🧑‍💻
            </div>
            <div>
                <asp:LinkButton ID="lnkLogout" runat="server" CssClass="btn-logout" OnClick="lnkLogout_Click">Logout</asp:LinkButton>
            </div>
        </div>

        <div class="content-container">
            <h2>Song list:</h2>
            <asp:GridView ID="gvSongs" runat="server" AutoGenerateColumns="False" CssClass="grid-songs" GridLines="None">
                <Columns>
                    <asp:BoundField DataField="ID_SONG" HeaderText="ID Canción" />
                    <asp:BoundField DataField="SONG_NAME" HeaderText="Nombre" />
                    <asp:BoundField DataField="SONG_PATH" HeaderText="Ruta" />
                    <asp:BoundField DataField="PLAYS" HeaderText="Reproducciones" />
                    <asp:TemplateField HeaderText="Reproducir">
                        <ItemTemplate>
                            <audio controls="controls" preload="none">
                                <source src='<%# Page.ResolveUrl(Eval("SONG_PATH").ToString().Replace("../", "~/")) %>' type="audio/mpeg" />
                                Tu navegador no soporta el reproductor de audio.
                            </audio>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </form>
</body>
</html>