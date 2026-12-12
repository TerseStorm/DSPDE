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
using static DSPRE.DecompEventWithId;
using Path = System.IO.Path;


namespace DSPRE
{
    /// <summary>Class to store relevant decomp data for editing.</summary>
    
    public class DecompWarpEvent : DecompEventWithId
    {
        [JsonPropertyName("dest_header_id")]
        public string DestHeaderId {get; set;}

        [JsonPropertyName("dest_warp_id")]
        public string DestWarpId {get; set;}

        public DecompWarpEvent(int xCoord, int zCoord, string destHeaderId, string destWarpId, string eventId=null) : base(xCoord, zCoord, eventId)
        {
            DestHeaderId = destHeaderId;
            DestWarpId = destWarpId;
        }

        public override string ToString()
        {
            return base.ToString() + "\n" +
            $"Dest Header Id: {DestHeaderId}\n" +
            $"Dest Warp Id: {DestWarpId}\n";
        }
    }
}