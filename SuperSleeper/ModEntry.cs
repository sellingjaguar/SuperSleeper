using System;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace SuperSleeper
{
    public class ModEntry : Mod
    {

        private ModConfig Config;

        public override void Entry(IModHelper helper)
        {
            Config = helper.ReadConfig<ModConfig>();
            helper.Events.GameLoop.GameLaunched += this.OnGameLaunched;
            helper.Events.GameLoop.UpdateTicked += this.inBed;
        }

        private void inBed(object sender, UpdateTickedEventArgs e)
        {
            bool valid = Game1.player.isInBed && !Game1.IsMultiplayer;

            if (valid)
            {
                if (Config.regenStamina) Game1.player.stamina = Game1.player.MaxStamina;
                if (Config.regenHealth) Game1.player.health = Game1.player.maxHealth;
            }
        }

        private void OnGameLaunched(object sender, GameLaunchedEventArgs e)
        {
            var configMenu = this.Helper.ModRegistry.GetApi<IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");
            if (configMenu is null) return;

            //register mod
            configMenu.Register(
                mod: this.ModManifest,
                reset: () => this.Config = new ModConfig(),
                save: () => this.Helper.WriteConfig(this.Config)
            );

            /*add options*/

            //regen stamina
            configMenu.AddBoolOption(
                mod: this.ModManifest,
                name: () => "Regen Stamina",
                tooltip: () => "Fills stamina when in bed",
                getValue: () => this.Config.regenStamina,
                setValue: value => this.Config.regenStamina = value
            );

            //regen health
            configMenu.AddBoolOption(
                mod: this.ModManifest,
                name: () => "Regen Health",
                tooltip: () => "Fills Health when in bed",
                getValue: () => this.Config.regenHealth,
                setValue: value => this.Config.regenHealth = value
            );

        }

    }
}
