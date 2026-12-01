using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Screens.Map;

namespace ActFloorCustomizer;

/// <summary>
/// Diagnostics only. Traces where a quill stroke is committed and lists every Harmony patch
/// that touches shop/merchant types, so the two reported problems can be attributed.
/// </summary>
internal static class ShopProbe
{
    private static readonly string[] Keywords = { "Merchant", "Shop", "Store" };

    public static void Report()
    {
        try
        {
            int reported = 0;
            foreach (MethodBase method in Harmony.GetAllPatchedMethods().ToList())
            {
                Type? declaring = method.DeclaringType;
                string name = (declaring?.FullName ?? "?") + "." + method.Name;
                bool shop = Keywords.Any(k => name.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0);
                if (!shop) continue;

                Patches? info = Harmony.GetPatchInfo(method);
                if (info == null) continue;
                IEnumerable<string> owners = info.Prefixes.Select(p => "pre:" + p.owner)
                    .Concat(info.Postfixes.Select(p => "post:" + p.owner))
                    .Concat(info.Transpilers.Select(p => "trans:" + p.owner))
                    .Concat(info.Finalizers.Select(p => "final:" + p.owner))
                    .Distinct();
                MapLayout.Diag("shoppatch " + name + " -> " + string.Join(",", owners));
                reported++;
            }
            MapLayout.Diag("shoppatch total=" + reported);
        }
        catch (Exception ex)
        {
            MapLayout.Diag("shoppatch failed: " + ex.Message);
        }
    }
}

/// <summary>Diagnostics only: logs the coordinates a quill stroke is committed with.</summary>
internal static class DrawProbe
{
    private static int _budget = 12;

    public static void Apply(Harmony harmony)
    {
        try
        {
            MethodInfo? begin = AccessTools.Method(typeof(NMapDrawings), "BeginLineLocal", new[] { typeof(Vector2), typeof(MegaCrit.Sts2.Core.Nodes.Screens.Map.DrawingMode?) });
            if (begin != null)
            {
                harmony.Patch(begin, prefix: new HarmonyMethod(AccessTools.Method(typeof(DrawProbe), nameof(BeginPrefix))));
                MapLayout.Diag("draw probe: BeginLineLocal patched");
            }
            MethodInfo? move = AccessTools.Method(typeof(NMapDrawings), "UpdateCurrentLinePositionLocal", new[] { typeof(Vector2) });
            if (move != null)
            {
                harmony.Patch(move, prefix: new HarmonyMethod(AccessTools.Method(typeof(DrawProbe), nameof(MovePrefix))));
                MapLayout.Diag("draw probe: UpdateCurrentLinePositionLocal patched");
            }
        }
        catch (Exception ex)
        {
            MapLayout.Diag("draw probe failed: " + ex.Message);
        }
    }

    private static void BeginPrefix(NMapDrawings __instance, Vector2 position) => Report("begin", __instance, position);

    private static void MovePrefix(NMapDrawings __instance, Vector2 position) => Report("move", __instance, position);

    private static void Report(string kind, NMapDrawings drawings, Vector2 local)
    {
        if (_budget <= 0) return;
        _budget--;
        try
        {
            Transform2D transform = drawings.GetGlobalTransform();
            Vector2 mouse = drawings.GetGlobalMousePosition();
            Vector2 mouseLocal = transform.AffineInverse() * mouse;
            string shape = "";
            foreach (Node child in drawings.GetChildren())
            {
                if (child is not Control holder) continue;
                SubViewport? vp = holder.GetNodeOrNull<SubViewport>("DrawViewport");
                TextureRect? rect = holder.GetNodeOrNull<TextureRect>("DrawViewportTextureRect");
                shape = $" holder={holder.Name} hSize={holder.Size.X:0.#}x{holder.Size.Y:0.#} hScale={holder.Scale.X:0.##},{holder.Scale.Y:0.##}" +
                        (vp == null ? " vp=null" : $" vp={vp.Size.X}x{vp.Size.Y}") +
                        (rect == null ? " rect=null" : $" rect={rect.Size.X:0.#}x{rect.Size.Y:0.#} src={rect.Texture?.GetWidth()}x{rect.Texture?.GetHeight()}");
            }
            MapLayout.Diag($"draw {kind} local={local.X:0.#},{local.Y:0.#} " +
                           $"mouseLocal={mouseLocal.X:0.#},{mouseLocal.Y:0.#} " +
                           $"origin={transform.Origin.X:0.#},{transform.Origin.Y:0.#} " +
                           $"size={drawings.Size.X:0.#}x{drawings.Size.Y:0.#} pos={drawings.Position.X:0.#},{drawings.Position.Y:0.#} " +
                           $"globalPos={drawings.GlobalPosition.X:0.#},{drawings.GlobalPosition.Y:0.#}{shape}");
        }
        catch (Exception ex)
        {
            MapLayout.Diag("draw probe failed: " + ex.Message);
        }
    }
}