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
    
    public class DecompTextData
    {
        [JsonPropertyName("id")]
        public string TextId {get; set;}
        

        [JsonPropertyName("en_US")]
        [JsonConverter(typeof(StringOrListConverter))]
        public List<string> Text {get; set;}

        public DecompTextData(string textId, List<string> text)
        {
            TextId = textId;
            Text = text;
        }

        public DecompTextData() {}

        public override string ToString()
        {
            return $"Text ID: {TextId}\n" +
                $"Text: {Text}\n";
        }
    }
}