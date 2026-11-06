using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.PoliMusicV3
{
    public class Song
    {
        private readonly string strConnectionString;

        public Song(string strConnString)
        {
            strConnectionString = strConnString;
        }

        public DataTable Read()
        {
            DataTable dtSongs = new DataTable();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                // Mapeamos [PLAYS] como [PLAYS_COUNT] o consultamos [PLAYS] directamente
                string sql = "SELECT [ID_SONG], [SONG_NAME], [SONG_PATH], [PLAYS] AS [PLAYS_COUNT] FROM [TBL_SONG]";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dtSongs);
                        return dtSongs;
                    }
                }
            }
        }

        public int IncrementPlayCount(int idSong)
        {
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                string sql = "UPDATE [TBL_SONG] SET [PLAYS] = [PLAYS] + 1 WHERE [ID_SONG] = @ID_SONG";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@ID_SONG", idSong);
                    con.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
