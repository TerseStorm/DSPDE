using DSPRE.Resources;
using DSPRE.ROMFiles;
using LibGit2Sharp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text.Json;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xaml;
using static DSPRE.RomInfo;
using static DSPRE.DecompMapMatrix;
using static DSPRE.DecompMapHeaderInfo;
using Path = System.IO.Path;


namespace DSPRE
{
    /// <summary>Class to store relevant decomp data for editing.</summary>
    
    public class DecompLocationNameData
    {
        public string LocationNameId {get; set;}
        public string LocationNameText {get; set;}

        public DecompLocationNameData(string locationNameId, string locationNameText)
        {
            LocationNameId = locationNameId;
            LocationNameText = locationNameText;
        }

        public DecompLocationNameData() {}

        public override string ToString()
        {
            return $"Location ID: {LocationNameId}\n" +
                $"Location Name: {LocationNameText}\n";
        }
    }
}