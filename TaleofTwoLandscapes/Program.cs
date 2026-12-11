using System.Diagnostics;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Fallout3;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Synthesis;

namespace TaleofTwoLandscapes;

public class Program
{
    public static async Task<int> Main(string[] args)
    {
        return await SynthesisPipeline.Instance
            .AddPatch<IFallout3Mod, IFallout3ModGetter>(RunPatch)
            .SetTypicalOpen(GameRelease.Fallout3, "TaleofTwoLandscapes.esp")
            .Run(args);
    }

    private static readonly Dictionary<FormKey, FormKey> Mappings = new();
    private static readonly ModKey FNVMod = new ModKey("FalloutNV", ModType.Master);
    private static readonly ModKey TTLMod = new ModKey("TaleOfTwoLandscapes", ModType.Master);
    private static readonly FormKey UnusedTextureOverride = new FormKey(FNVMod, 0x00015457);

    private static void PrepareMappings()
    {
        var mappings = new string[]
        {
            // excerpted from [#] [INF] - TTL Auto-Patcher.pas
            "Asphalt02 [LTEX:000009CA]=TTLAsphalt02 [LTEX:1200080F]",
            "Asphalt03 [LTEX:000009CB]=TTLAsphalt03 [LTEX:12000810]",
            "BurntGround01 [LTEX:000BB209]=TTLBurntGround01 [LTEX:12000840]",
            "ChemicalBarrenWastes01 [LTEX:000357BC]=TTLChemicalBarrenWastes01 [LTEX:12000832]",
            "CrackedDirtBarrenWastes01 [LTEX:000357B8]=TTLCrackedDirtBarrenWastes01 [LTEX:12000830]",
            "Dirt01 [LTEX:00000A0D]=TTLDirt01 [LTEX:12000811]",
            "Dirt10 [LTEX:00000A8A]=TTLDirt10 [LTEX:12000814]",
            "DirtBarrenWastes01 [LTEX:000357BA]=TTLDirtBarrenWastes01 [LTEX:12000831]",
            "GravelRoadWasteland01 [LTEX:000BC119]=TTLGravelRoadWasteland01 [LTEX:12000841]",
            "GroundLitterHeavy01 [LTEX:00014E24]=TTLGroundLitterHeavy01 [LTEX:12000817]",
            "GroundLitterLite01 [LTEX:00014E27]=TTLGroundLitterLite01 [LTEX:12000818]",
            "LAsphaltWasteland01 [LTEX:0001F958]=TTLLAsphaltWasteland01 [LTEX:12000823]",
            "LAsphaltWasteland02 [LTEX:0001F95C]=TTLLAsphaltWasteland02 [LTEX:12000824]",
            "LAsphaltWasteland03 [LTEX:0001F95D]=TTLLAsphaltWasteland03 [LTEX:12000825]",
            "LDirtMudWasteland01 [LTEX:00015455]=TTLLDirtMudWasteland01 [LTEX:12000819]",
            "LDirtPathWasteland01 [LTEX:00020524]=TTLLDirtPathWasteland01 [LTEX:12000826]",
            "LDirtPebblesCanyon01 [LTEX:0002FAE4]=TTLLDirtPebblesCanyon01 [LTEX:12000828]",
            "LDirtPebblesCanyon01Grass [LTEX:000A795A]=TTLLDirtPebblesCanyon01Grass [LTEX:1200083D]",
            "LDirtScumWasteland01 [LTEX:00015456]=TTLLDirtScumWasteland01 [LTEX:1200081A]",
            "LDirtScumWasteland01Grass [LTEX:00018808]=TTLLDirtScumWasteland01Grass [LTEX:12000822]",
            "LDirtScumWasteland02Grass [LTEX:00063A8E]=TTLLDirtScumWasteland02Grass [LTEX:1200083B]",
            "LDirtWasteland01 [LTEX:00015457]=TTLLDirtWasteland01 [LTEX:1200081B]",
            "LGrassGreenSuburbs [LTEX:00032C86]=TTLLGrassGreenSuburbs [LTEX:12000829]",
            "LMudDirtWasteland01 [LTEX:00015458]=TTLLMudDirtWasteland01 [LTEX:1200081C]",
            "LMudWasteland01 [LTEX:0001545F]=TTLLMudWasteland01 [LTEX:12000821]",
            "LooseRocksBarrenWaste01 [LTEX:000357B6]=TTLLooseRocksBarrenWaste01 [LTEX:1200082F]",
            "LPebblesDirtWasteland01 [LTEX:00015459]=TTLLPebblesDirtWasteland01 [LTEX:1200081D]",
            "LRockCanyon01 [LTEX:0003A764]=TTLLRockCanyon01 [LTEX:12000836]",
            "LRockCanyonRubble01 [LTEX:00038A26]=TTLLRockCanyonRubble01 [LTEX:12000834]",
            "LRockCanyonRubbleDirt01 [LTEX:00038A28]=TTLLRockCanyonRubbleDirt01 [LTEX:12000835]",
            "LRocksPebblesWasteland01 [LTEX:0001545A]=TTLLRocksPebblesWasteland01 [LTEX:1200081E]",
            "LRockWasteland01 [LTEX:00014C70]=TTLLRockWasteland01 [LTEX:12000816]",
            "LRockWasteland02 [LTEX:0001545B]=TTLLRockWasteland02 [LTEX:1200081F]",
            "LRockWasteland04 [LTEX:0001545D]=TTLLRockWasteland04 [LTEX:12000820]",
            "LRockWasteland05 [LTEX:000B7083]=TTLLRockWasteland05 [LTEX:1200083F]",
            "LRubbleBrick [LTEX:0009565C]=TTLLRubbleBrick [LTEX:1200083C]",
            "LRubblePile03 [LTEX:00000A1E]=TTLLRubblePile03 [LTEX:12000812]",
            "LRubblePile05 [LTEX:00000A1F]=TTLLRubblePile05 [LTEX:12000813]",
            "LRubbleRockWasteland01 [LTEX:000B7082]=TTLLRubbleRockWasteland01 [LTEX:1200083E]",
            "LScrubDirtCanyon01 [LTEX:0002FAE3]=TTLLScrubDirtCanyon01 [LTEX:12000827]",
            "LScrubDirtCanyon01Grass [LTEX:00063A8D]=TTLLScrubDirtCanyon01Grass [LTEX:1200083A]",
            "LScrubDirtCanyon01Sage [LTEX:00061EAE]=TTLLScrubDirtCanyon01Sage [LTEX:12000838]",
            "MuckLowlands01 [LTEX:00034133]=TTLMuckLowlands01 [LTEX:1200082B]",
            "MudSlimeLowlands01 [LTEX:0003412D]=TTLMudSlimeLowlands01 [LTEX:1200082A]",
            "Pavement [LTEX:000035A7]=TTLPavement [LTEX:12000815]",
            "RiverBedLowlands01 [LTEX:0003414E]=TTLRiverBedLowlands01 [LTEX:1200082C]",
            "RiverBedLowlands02 [LTEX:00034156]=TTLRiverBedLowlands02 [LTEX:1200082D]",
            "RootsBarrenWastes01 [LTEX:000357B4]=TTLRootsBarrenWastes01 [LTEX:1200082E]",
            "RootsBarrenWastesGrass01 [LTEX:0004316D]=TTLRootsBarrenWastesGrass01 [LTEX:12000837]",
            "ScrubBarrenWastes01 [LTEX:000357BE]=TTLScrubBarrenWastes01 [LTEX:12000833]",
            "ScrubBarrenWastes01Sage [LTEX:00063A8C]=TTLScrubBarrenWastes01Sage [LTEX:12000839]",
        };
        const string startSentinel = "LTEX:";
        const string endSentinel = "]";
        foreach (var mapping in mappings)
        {
            var parts = mapping.Split('=');
            if (parts.Length != 2)
                throw new Exception($"Invalid mapping {mapping}");
            var source = parts[0];
            var target = parts[1];
            var sourceStart = source.IndexOf(startSentinel) + startSentinel.Length;
            var sourceEnd = source.IndexOf(endSentinel, sourceStart);
            var targetStart = target.IndexOf(startSentinel) + startSentinel.Length;
            var targetEnd = target.IndexOf(endSentinel, targetStart);
            if (sourceStart < 0 || sourceEnd < 0 || targetStart < 0 || targetEnd < 0)
                throw new Exception($"Invalid mapping {mapping}");
            var sourceFormId = source.Substring(sourceStart, sourceEnd - sourceStart);
            var targetFormId = target.Substring(targetStart, targetEnd - targetStart);
            if (!uint.TryParse(sourceFormId, System.Globalization.NumberStyles.HexNumber, null, out uint sourceFormKey))
                throw new Exception($"Invalid source form key {sourceFormId} in mapping {mapping}");
            if (!uint.TryParse(targetFormId, System.Globalization.NumberStyles.HexNumber, null, out uint targetFormKey))
                throw new Exception($"Invalid target form key {targetFormId} in mapping {mapping}");
            // mask the form keys to remove mod portion, since we only care about the base form id
            sourceFormKey &= 0x00FFFFFF;
            targetFormKey &= 0x00FFFFFF;
            Mappings[new FormKey(FNVMod, sourceFormKey)] = new FormKey(TTLMod, targetFormKey);
        }
    }

    public static void RunPatch(IPatcherState<IFallout3Mod, IFallout3ModGetter> state)
    {
        PrepareMappings();
        var unusedTextureOverrideLink = state.LinkCache.Resolve<ILandscapeTextureGetter>(UnusedTextureOverride).ToLink();

        Console.WriteLine("Patches LANDscape records to conform to TTL conventions");

        var landscapeRecords = 0;
        var outOfScope = 0;
        var unedited = 0;
        var updated = 0;
        foreach (var landscape in state.LoadOrder.PriorityOrder.Landscape().WinningContextOverrides(state.LinkCache))
        {
            ++landscapeRecords;
            // Skip if not overridden
            if (landscape.ModKey == TTLMod)
            {
                Debug.WriteLine($"{landscape.Record.FormKey} is not overridden after TaleOfTwoLandscapes.esm");
                ++unedited;
                continue;
            }
            var landLink = state.LinkCache.Resolve<ILandscapeGetter>(landscape.Record.FormKey).ToLink();
            // Ensure there is an override from TTL
            bool ttlHasOverride = false;
            foreach (var context in landLink.ResolveAllContexts<IFallout3Mod, IFallout3ModGetter, ILandscape, ILandscapeGetter>(state.LinkCache))
            {
                if (context.ModKey == TTLMod)
                {
                    ttlHasOverride = true;
                    break;
                }
            }
            if (!ttlHasOverride)
            {
                Debug.WriteLine($"{landscape.Record.FormKey} is not overridden in TaleOfTwoLandscapes.esm");
                ++outOfScope;
                continue;
            }
            var layerUpdates = 0;
            int layerIndex = -1;
            ILandscape newLandscape = null;
            foreach (var layer in landscape.Record.Layers)
            {
                ++layerIndex;
                if (layer.Header is null)
                {
                    continue;
                }
                else if (layer.Header.Texture.IsNull)
                {
                    Console.WriteLine($"Setting {landscape.Record.FormKey} layer {layerIndex} to {UnusedTextureOverride}");
                    if (newLandscape is null)
                    {
                        newLandscape = landscape.GetOrAddAsOverride(state.PatchMod);
                    }
                    // not in script - override empty texture with TTL's preferred texture
                    newLandscape.Layers[layerIndex].Header!.Texture = unusedTextureOverrideLink;
                    ++layerUpdates;
                }
                else if (Mappings.TryGetValue(layer.Header.Texture.FormKey, out var newFormKey))
                {
                    Console.WriteLine($"Updating {landscape.Record.FormKey} layer {layerIndex} from {layer.Header.Texture.FormKey} to {newFormKey}");
                    if (newLandscape is null)
                    {
                        newLandscape = landscape.GetOrAddAsOverride(state.PatchMod);
                    }
                    newLandscape.Layers[layerIndex].Header!.Texture = state.LinkCache.Resolve<ILandscapeTextureGetter>(newFormKey).ToLink();
                    ++layerUpdates;
                }
            }
            if (layerUpdates > 0)
            {
                ++updated;
            }
        }

        Console.WriteLine("Total LAND records {0}, updated {3} (out of scope {1}, TTL has winning override {2})",
            landscapeRecords, outOfScope, unedited, updated);
    }
}