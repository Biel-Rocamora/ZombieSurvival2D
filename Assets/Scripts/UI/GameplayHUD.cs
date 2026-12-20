using L = ZombieSurvival.UI.GameLanguage;
using UnityEngine;
using ZombieSurvival.Gameplay;
using ZombieSurvival.Weapons;
namespace ZombieSurvival.UI
{
    public static class GameplayHUD
    {
        public static void Draw(Rect area, IPlayerViewTarget actor)
        {
            using (NeonUI.Use())
            {
                var x = area.x + 8; var y = area.y + 8; var width = area.width - 16;
                NeonUI.Fill(new Rect(x, y, width, 78), new Color(0.025f, 0.045f, 0.08f, 0.94f));
                NeonUI.Fill(new Rect(x, y, 4, 78), Player.PlayerPalette.ForNumber(actor.Number));
                var component = actor as MonoBehaviour; var inventory = component != null ? component.GetComponent<WeaponInventory>() : null;
                var pvp = component != null && component.GetComponent<Player.PlayerHealth>()?.AllowPlayerDamage == true;
                var goal = pvp ? 10 : 30;
                var training = (actor as Player.LocalPlayerView)?.IsTraining == true;
                var current = inventory?.Current; var weapon = current?.Data != null ? GameLanguage.Text(current.Data.displayName) : L.Text("Sin arma");
                GUI.Label(new Rect(x + 10, y + 3, width - 18, 22), "J" + actor.Number + " · " + actor.DisplayName + "   |   " + actor.ViewKills + (training ? "" : "/" + goal) + (pvp ? L.Text(" BAJAS PvP") : L.Text(" BAJAS ZOMBI")), NeonUI.Small);
                GUI.Label(new Rect(x + 10, y + 26, width - 18, 24), "HP " + actor.ViewHealth + "/" + actor.ViewMaxHealth + "   $ " + actor.ViewCoins + "   " + weapon, NeonUI.Small);
                GUI.Label(new Rect(x + 10, y + 49, width - 18, 24), "MUN " + actor.ViewAmmo + "/" + actor.ViewReserve + (current?.IsReloading == true ? L.Text(" · RECARGANDO") : "") + L.Text("  · OBJETIVO: ") + (training ? L.Text("LIBRE") : goal.ToString()), NeonUI.Small);
                NeonUI.Fill(new Rect(x + 10, y + 74, (width - 20) * Mathf.Clamp01((float)actor.ViewHealth / Mathf.Max(1, actor.ViewMaxHealth)), 3), NeonUI.Cyan);
            }
        }
        public static void Wave(Camera camera, WaveSnapshot wave)
        {
            if (camera == null || wave == null || !wave.running) return;
            var rect = camera.pixelRect; GUI.Label(new Rect(rect.x + 8, Screen.height - rect.yMax + 89, rect.width - 16, 25), wave.Label, NeonUI.Small);
        }
    }
}
