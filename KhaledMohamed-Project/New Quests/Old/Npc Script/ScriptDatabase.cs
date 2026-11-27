//Project by BaussHacker aka. L33TS

using ProjectX_V3_Lib.ScriptEngine;
using ProjectX_V3_Lib.Extensions;
using System.Linq;
using System.Reflection;
using KhaledMohamed.Network.GamePackets;
using KhaledMohamed;
using System;

namespace ProjectX_V3_Game.Database
{
    /// <summary>
    /// Description of ScriptDatabase.
    /// </summary>
    public class ScriptDatabase
    {
        private static System.Type[] GetTypesInNamespace(Assembly assembly, string nameSpace)
        {
            return assembly.GetTypes().Where(t => String.Equals(t.Namespace, nameSpace, StringComparison.Ordinal)).ToArray();
        }

        public static ScriptSettings cssettings;

        /// <summary>
        /// Loads the global script settings.
        /// </summary>
        public static void LoadSettings()
        {
            // KhaledMohamed.Console.WriteLine("Loading Script Settings...");

            cssettings = new ScriptSettings();
            //  cssettings.AddNamespace("KhaledMohamed.Npcs"); // will add some functions to this later, not entirely npc restricted, but mostly hence why it's also used by ItemScripts!
            cssettings.AddNamespace("System");
            cssettings.AddNamespace("System.Collections.Generic");
            cssettings.AddNamespace("System.Linq");
            cssettings.AddNamespace("System.Text");
            cssettings.AddNamespace("KhaledMohamed.Client");
            cssettings.AddNamespace("KhaledMohamed.Network");
            cssettings.AddNamespace("KhaledMohamed.Interfaces");
            cssettings.AddNamespace("KhaledMohamed.Network.GamePackets");
            cssettings.AddNamespace("KhaledMohamed.Game.ConquerStructures.Society");
            cssettings.AddNamespace("KhaledMohamed.Game.ConquerStructures");
            cssettings.AddNamespace("KhaledMohamed.Database");
            cssettings.AddNamespace("System.Text.RegularExpressions");
            cssettings.AddNamespace("System.Drawing");
            cssettings.AddNamespace("KhaledMohamed.Game");
            ScriptEngine.SetNamespaces(cssettings);

            cssettings.Framework = "v4.0";
            cssettings.Language = ScriptLanguage.CSharp;

            KhaledMohamed.Console.WriteLine(cssettings._namespaces.Count + " Script Settings Loaded...");
        }

        /// <summary>
        /// Loads all the npc scripts.
        /// </summary>
        public static void LoadNPCScripts()
        {

            //KhaledMohamed.Console.WriteLine("Loading NPC Scripts...");

            ScriptSettings x = cssettings.DeepClone();

            //  x.ScriptLocation = @"\\NPCScripts";
            //   x.AddScriptType(typeof(Message));

            World.ScriptEngine = new ScriptEngine(x, 10000); // scripts updates every 10 sec.
            World.ScriptEngine.Check_Updates();

            KhaledMohamed.Console.ForegroundColor = ConsoleColor.Green;
            // KhaledMohamed.Console.WriteLine(World.ScriptEngine.scriptCollection.scripts.Count + "  NPC Scripts Loaded...");


        }
    }
}
