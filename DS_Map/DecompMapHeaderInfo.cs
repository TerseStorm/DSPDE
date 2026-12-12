using DSPRE.Resources;
using DSPRE.ROMFiles;
using LibGit2Sharp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xaml;
using static DSPRE.RomInfo;
using Path = System.IO.Path;


namespace DSPRE
{
    /// <summary>Class to store data for a given matrix.</summary>
    
    public class DecompMapHeaderInfo
    {
        public string HeaderId {get; set;}
        public int AreaDataId {get; set;}
        public string MapMatrixGroup {get; set;}
        public string LocationName {get; set;}
        public string TextBank {get; set;}
        public string PopupStyle {get; set;}
        public string Weather {get; set;}
        public string CameraType {get; set;}
        public string BattleBackground {get; set;}
        public string MapType {get; set;}
        public int Preloaded {get; set;}
        public string MusicDay {get; set;}
        public string MusicNight {get; set;}
        public bool IsBikeAllowed {get; set;}
        public bool IsRunningAllowed {get; set;}
        public bool IsEscapeRopeAllowed {get; set;}
        public bool IsFlyAllowed {get; set;}
        public string HeaderDataPath {get; set;}
        public string ScriptPath {get; set;}
        public string EventsPath {get; set;}
        public string EncountersPath {get; set;}

        public DecompMapHeaderInfo(
            string headerId,
            int areaDataId,
            string mapMatrixGroup,
            string locationName,
            string textBank,
            string popupStyle,
            string weather,
            string cameraType,
            string battleBackground,
            string mapType,
            int preloaded,
            string musicDay,
            string musicNight,
            bool isBikeAllowed,
            bool isRunningAllowed,
            bool isEscapeRopeAllowed,
            bool isFlyAllowed,
            string headerDataPath,
            string scriptPath,
            string eventsPath,
            string encountersPath
        )
        {
            HeaderId = headerId;
            AreaDataId = areaDataId;
            MapMatrixGroup = mapMatrixGroup;
            LocationName = locationName;
            TextBank = textBank;
            PopupStyle = popupStyle;
            Weather = weather;
            CameraType = cameraType;
            BattleBackground = battleBackground;
            MapType = mapType;
            Preloaded = preloaded;
            MusicDay = musicDay;
            MusicNight = musicNight;
            IsBikeAllowed = isBikeAllowed;
            IsRunningAllowed = isRunningAllowed;
            IsEscapeRopeAllowed = isEscapeRopeAllowed;
            IsFlyAllowed = isFlyAllowed;
            HeaderDataPath = headerDataPath;
            ScriptPath = scriptPath;
            EventsPath = eventsPath;
            EncountersPath = encountersPath;
        }

        public static DecompMapHeaderInfo FromJson(string directory, string fileName)
        {
            try
            {
                string headerPath = Path.Combine(directory, "header.json");
                string jsonText = File.ReadAllText(headerPath);
                AppLogger.Info("Read JSON: " + jsonText);
                JsonElement item = JsonDocument.Parse(jsonText).RootElement;
                string scriptPath = Path.Combine(directory, "scripts.s");
                string eventsPath = Path.Combine(directory, "events.json");
                string encountersPath = Path.Combine(directory, "encounters.json");
                if (!File.Exists(encountersPath))
                {
                    encountersPath = null;
                }

                DecompMapHeaderInfo header = new DecompMapHeaderInfo(
                        "MAP_HEADER_" + fileName.ToUpper(),
                        StripLabel("area_data_", item.GetProperty("areaData").Deserialize<string>()),
                        item.GetProperty("mapGroup").Deserialize<string>(),
                        item.GetProperty("locationName").Deserialize<string>(),
                        item.GetProperty("textBank").Deserialize<string>(),
                        item.GetProperty("popupStyle").Deserialize<string>(),
                        item.GetProperty("weather").Deserialize<string>(),
                        item.GetProperty("cameraType").Deserialize<string>(),
                        item.GetProperty("battleBackground").Deserialize<string>(),
                        item.GetProperty("mapType").Deserialize<string>(),
                        item.GetProperty("preloaded").Deserialize<int>(),
                        item.GetProperty("musicDay").Deserialize<string>(),
                        item.GetProperty("musicNight").Deserialize<string>(),
                        item.GetProperty("isBikeAllowed").Deserialize<bool>(),
                        item.GetProperty("isRunningAllowed").Deserialize<bool>(),
                        item.GetProperty("isEscapeRopeAllowed").Deserialize<bool>(),
                        item.GetProperty("isFlyAllowed").Deserialize<bool>(),
                        directory,
                        scriptPath,
                        eventsPath,
                        encountersPath
                );
                return header;

            } catch (UnauthorizedAccessException e)
            {
                AppLogger.Error(e.ToString());
                throw new UnauthorizedAccessException(e.ToString());
            }
            
        }

        public static int StripLabel(string prefix, string str)
        {
            if (str.StartsWith(prefix))
            {
                return int.Parse(str.Replace(prefix, ""));
            } else
            {
                throw new InvalidOperationException ("Invalid string-prefix combo");
            }
        }

        public override string ToString()
        {
            return "\n" + 
                $"Header ID: {HeaderId}\n" +
                $"Area Data ID: {AreaDataId}\n" +
                $"Location Name: {LocationName}\n" +
                $"Text Bank: {TextBank}\n" +
                $"Popup Card Style: {PopupStyle}\n" +
                $"Weather: {Weather}\n" +
                $"Camera Type: {CameraType}\n" +
                $"Battle Background: {BattleBackground}\n" +
                $"Map Type: {MapType}\n" +
                $"Preloaded: {Preloaded}\n" +
                $"Music (Day): {MusicDay}\n" +
                $"Music (Night): {MusicNight}\n" +
                $"Bike Allowed: {IsBikeAllowed}\n" +
                $"Running Allowed: {IsRunningAllowed}\n" +
                $"Escape Rope Allowed: {IsEscapeRopeAllowed}\n" +
                $"Fly Allowed: {IsFlyAllowed}\n" +
                $"Header Data Path: {HeaderDataPath}\n" +
                $"Script File Path {ScriptPath}\n" +
                $"Events File Path {EventsPath}\n" +
                $"Encounters File Path {EncountersPath}";
        }
    }
}