<%@ Page Title="PoliMusic - Canciones" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Song.aspx.cs" Inherits="WebAppPoliMusicV3.Song" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        :root {
            --purple-primary: #7C4DFF;
            --purple-light: #ECE4FF;
            --purple-accent: #B388FF;
            --purple-dark: #311B92;
            --bg-card: #FFFFFF;
            --text-main: #2A2438;
            --text-muted: #6E6A7C;
        }

        .song-container {
            max-width: 950px;
            margin: 2rem auto;
            padding: 2.5rem;
            background: rgba(255, 255, 255, 0.95);
            border-radius: 24px;
            box-shadow: 0 10px 30px rgba(124, 77, 255, 0.08);
            backdrop-filter: blur(10px);
        }

        .song-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 2rem;
            border-bottom: 2px solid var(--purple-light);
            padding-bottom: 1rem;
        }

        .song-title {
            color: var(--purple-dark);
            font-weight: 700;
            font-size: 1.8rem;
            letter-spacing: -0.5px;
            margin: 0;
        }

        .user-badge {
            background-color: var(--purple-light);
            color: var(--purple-dark);
            padding: 8px 16px;
            border-radius: 50px;
            font-weight: 600;
            font-size: 0.9rem;
            display: inline-flex;
            align-items: center;
            gap: 8px;
        }

        .table-lila {
            width: 100%;
            border-collapse: separate;
            border-spacing: 0 10px;
        }

        .table-lila th {
            background-color: transparent;
            color: var(--text-muted);
            font-weight: 600;
            text-transform: uppercase;
            font-size: 0.75rem;
            letter-spacing: 1px;
            padding: 12px 16px;
            border: none;
        }

        .table-lila tr.song-row {
            background-color: #FBF9FF;
            transition: all 0.25s ease;
            border-radius: 12px;
        }

        .table-lila tr.song-row:hover {
            background-color: var(--purple-light);
            transform: translateY(-2px);
            box-shadow: 0 4px 12px rgba(124, 77, 255, 0.12);
        }

        .table-lila td {
            padding: 14px 16px;
            color: var(--text-main);
            vertical-align: middle;
            border-top: 1px solid rgba(179, 136, 255, 0.15);
            border-bottom: 1px solid rgba(179, 136, 255, 0.15);
        }

        .table-lila td:first-child {
            border-top-left-radius: 12px;
            border-bottom-left-radius: 12px;
            border-left: 1px solid rgba(179, 136, 255, 0.15);
            font-weight: 600;
            color: var(--purple-primary);
        }

        .table-lila td:last-child {
            border-top-right-radius: 12px;
            border-bottom-right-radius: 12px;
            border-right: 1px solid rgba(179, 136, 255, 0.15);
        }

        .custom-audio {
            height: 40px;
            outline: none;
            border-radius: 20px;
            width: 100%;
            max-width: 300px;
        }

        .custom-audio::-webkit-media-controls-panel {
            background-color: #F0EBFF;
        }

        .badge-plays {
            background-color: #EDE7F6;
            color: var(--purple-dark);
            padding: 4px 12px;
            border-radius: 12px;
            font-size: 0.85rem;
            font-weight: 600;
        }
    </style>

    <div class="song-container">
        <div class="song-header">
            <h2 class="song-title">🎧 Biblioteca de Canciones</h2>
            <div class="user-badge">
                <span>Welcome</span> 
                <asp:Label ID="lblUserName" runat="server" Text="nombre.apellido"></asp:Label> 🎧
            </div>
        </div>

        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" Font-Bold="true" Style="margin-bottom: 15px; display: block;"></asp:Label>

        <asp:GridView ID="gvSongs" runat="server" AutoGenerateColumns="False" CssClass="table-lila" GridLines="None" OnRowDataBound="gvSongs_RowDataBound">
            <RowStyle CssClass="song-row" />
            <Columns>
                <asp:BoundField DataField="ID_SONG" HeaderText="ID" ItemStyle-Width="60px" />
                <asp:BoundField DataField="SONG_NAME" HeaderText="Título" ItemStyle-Font-Bold="true" />
                <asp:TemplateField HeaderText="Ruta del Archivo">
                    <ItemTemplate>
                        <small style="color: var(--text-muted);"><%# Eval("SONG_PATH") %></small>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Reproducciones" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <span class="badge-plays"><%# Eval("PLAYS_COUNT") %></span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Reproductor" ItemStyle-Width="320px">
                    <ItemTemplate>
                        <audio class="custom-audio" controls preload="none">
                            <source src='<%# ResolveUrl(Eval("SONG_PATH").ToString()) %>' type="audio/mpeg" />
                            Tu navegador no soporta el reproductor de audio.
                        </audio>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>