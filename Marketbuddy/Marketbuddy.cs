using System;
using System.Reflection;
using System.Threading.Tasks;
using Dalamud.Game.ClientState.Keys;
using Dalamud.Game.Command;
using Dalamud.Game.Text;
using Dalamud.Logging;
using Dalamud.Plugin;
using Dalamud.Utility.Signatures;
using FFXIVClientStructs;
using FFXIVClientStructs.FFXIV.Client.UI;
using FFXIVClientStructs.FFXIV.Component.GUI;
using FFXIVClientStructs.Interop;
using Dalamud.Bindings.ImGui;
using Marketbuddy.Common;
using Marketbuddy.Structs;
using static Marketbuddy.Common.Dalamud;

namespace Marketbuddy
{
    public unsafe class Marketbuddy : IDalamudPlugin
    {
        private const string commandName = "/mbuddy";
        private IDalamudPluginInterface.LanguageChangedDelegate? refreshCommandHelp;

        internal PluginUI PluginUi { get; private set; }

        internal MarketGuiEventHandler MarketGuiEventHandler { get; private set; }

        // Assembly compatible with dev & published versions 
        public string AssemblyLocation { get; set; } = Assembly.GetExecutingAssembly().Location;
        public string Name => "Marketbuddy";

        public Marketbuddy(IDalamudPluginInterface pluginInterface)
        {
            try
            {
                DalamudInitialize(pluginInterface);
                Loc.Init(pluginInterface);
                
                MarketGuiEventHandler = new MarketGuiEventHandler();

                PluginUi = new PluginUI(this);

                var commandInfo = new CommandInfo(OnCommand);
                refreshCommandHelp = _ => commandInfo.HelpMessage = Loc.T("Show plugin configuration window.");
                refreshCommandHelp(pluginInterface.UiLanguage);
                Common.Dalamud.CommandManager.AddHandler(commandName, commandInfo);
                pluginInterface.LanguageChanged += refreshCommandHelp;

                PluginInterface.UiBuilder.Draw += DrawUi;
                PluginInterface.UiBuilder.OpenConfigUi += DrawConfigUi;
                IPCManager.Init();

            }
            catch (Exception e)
            {
                if (e is not OperationCanceledException)
                    Log.Error(e, "Error loading plugin");
            }
        }

        public void Dispose()
        {
            IPCManager.Shutdown();
            PluginInterface.UiBuilder.Draw -= DrawUi;
            PluginInterface.UiBuilder.OpenConfigUi -= DrawConfigUi;
            Common.Dalamud.CommandManager.RemoveHandler(commandName);
            PluginUi.Dispose();
            MarketGuiEventHandler.Dispose();
            Commons.Dispose();
            if (refreshCommandHelp is not null)
                PluginInterface.LanguageChanged -= refreshCommandHelp;
            Loc.Dispose();
        }

        private void OnCommand(string command, string args)
        {
            if (command == commandName)
                PluginUi.SettingsVisible = !PluginUi.SettingsVisible;
        }

        private void DrawUi()
        {
            PluginUi.Draw();
        }

        private void DrawConfigUi()
        {
            PluginUi.SettingsVisible = true;
        }
    }
}