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
    
    public class DecompScriptData
    {
        public Dictionary<string, int> ScriptDeclarations {get; set;}

        public string Plaintext {get; set;}

        public string FilePath {get; set;}

        public bool IsLevelScript {get; set;}

        public DecompScriptData(string plaintext, string filePath, bool isLevelScript) 
        {
            Plaintext = plaintext;
            FilePath = filePath;
            ScriptDeclarations = GetStartLines();
            IsLevelScript = isLevelScript;
        }

        public DecompScriptData(string filePath, string resourceFolderName)
        {
            Plaintext = File.ReadAllText(filePath);
            IsLevelScript = filePath.Contains(Path.Combine(resourceFolderName, "scripts"));
            FilePath = filePath;
            ScriptDeclarations = GetStartLines();
        }

        public Dictionary<string, int> GetStartLines()
        {
            Dictionary<string, int> declarations = new Dictionary<string, int>();
            string[] lines = Plaintext.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Contains(":"))
                {
                    string funcName = lines[i].Replace(":", "");
                    declarations.Add(funcName, i+1);
                }
            }
            return declarations;
        }

        public bool hasNoScripts()
        {
            return ScriptDeclarations.Keys.ToArray().Length == 0;
        }

        public bool SaveToFileDefaultDir()
        {
            try
            {
                File.WriteAllText(FilePath, Plaintext);
                return true;
            } catch (IOException e)
            {
                AppLogger.Error(e.ToString());
                return false;
            }
        }

        public string[] Lines()
        {
            return Plaintext.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
        }

        public override string ToString()
        {
            return "\n" +
            $"Plaintext: {Plaintext}\n" +
            $"File Path: {FilePath}\n" +
            $"Is Level Script: {IsLevelScript}\n";
        }
    }

}