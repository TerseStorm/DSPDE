using DSPRE.Resources;
using DSPRE.ROMFiles;
using LibGit2Sharp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xaml;
using static DSPRE.RomInfo;
using static DSPRE.DecompMapMatrix;
using static DSPRE.DecompMapHeaderInfo;
using static DSPRE.StringOrListConverter;
using Path = System.IO.Path;


namespace DSPRE
{
    /// <summary>Class to store relevant decomp data for editing.</summary>
    
    public class ObjectEventCloneData
    {
        [JsonPropertyName("map")]
        public string MapHeaderId {get; set;}
        [JsonPropertyName("id")]
        public string CloneId {get; set;}

        public ObjectEventCloneData(string mapHeaderId, string cloneId)
        {
            MapHeaderId = mapHeaderId;
            CloneId = cloneId;
        }

        public override string ToString()
        {
            return base.ToString() + "\n" +
            $"Map Header Id: {MapHeaderId}\n" +
            $"Clone Id: {CloneId}\n";
        }
    }
}