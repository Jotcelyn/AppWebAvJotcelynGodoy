using System;
using System.Collections.Generic;
using System.Web;

namespace WebAppPoliMusicV2.Entities
{

    public class Song
    {
        public Song()
        {
        }

        public Song(int idSong, string songName, string songPath, int plays)
        {
            ID_SONG = idSong;
            SONG_NAME = songName;
            SONG_PATH = songPath;
            PLAYS = plays;
        }

        public int ID_SONG { get; set; }
        public string SONG_NAME { get; set; }
        public string SONG_PATH { get; set; }
        public int PLAYS { get; set; }
    }
}