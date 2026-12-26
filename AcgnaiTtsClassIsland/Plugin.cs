
using ClassIsland.Core;
using ClassIsland.Core.Abstractions;
using ClassIsland.Core.Attributes;
using ClassIsland.Core.Extensions.Registry;
using AcgnaiTtsClassIsland.Controls.SpeechProviderSettingsControls;
using AcgnaiTtsClassIsland.Services.SpeechService;
using AcgnaiTtsClassIsland.Shared;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.IO;
using SoundFlow.Abstracts;

namespace AcgnaiTtsClassIsland
{
    [PluginEntrance]
    public class Plugin : PluginBase
    {
        public override void Initialize(HostBuilderContext context, IServiceCollection services)
        {
            services.AddSpeechProvider<AcgnaiTtsSpeechService, AcgnaiTtsSettingsControl>();
            GlobalConstants.PluginConfigFolder = PluginConfigFolder;
            Console.WriteLine(Path.GetDirectoryName(PluginConfigFolder));
        }
    }
}
