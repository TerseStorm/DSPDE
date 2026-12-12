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
using static DSPRE.ScriptedDecompEvent;
using Path = System.IO.Path;


namespace DSPRE
{
    /// <summary>Class to store relevant decomp data for editing.</summary>
    
    public class DecompBGEvent : ScriptedDecompEvent
    {
        [JsonPropertyName("type")]
        public string BGType {get; set;}

        [JsonPropertyName("player_facing_dir")]
        public string PlayerFacingDir {get; set;}

        [JsonPropertyName("hidden_item")]
        public string HiddenItem {get; set;}

        [JsonIgnore]
        public bool HasHiddenItem {get; set;}

        public DecompBGEvent(int xCoord, int zCoord, int yCoord, string playerFacingDir, string scriptId = null,  string bgType = null, string hiddenItem = null, string eventId=null) : base(xCoord, zCoord, yCoord, scriptId, eventId)
        {
            BGType = bgType;
            PlayerFacingDir = playerFacingDir;
            HiddenItem = hiddenItem;
            HasHiddenItem = hiddenItem != null;
        }

        public override string ToString()
        {
            return base.ToString() + "\n" +
            $"BG Type: {BGType}\n" +
            $"Player Facing Dir: {PlayerFacingDir}\n" +
            $"Hidden Item: {HiddenItem}\n" +
            $"Has Hidden Item: {HasHiddenItem}\n";
        }
    }
}