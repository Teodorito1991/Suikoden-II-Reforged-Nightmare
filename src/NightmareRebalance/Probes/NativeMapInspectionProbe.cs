using BepInEx;
using System.Diagnostics;
using System.Text.Json;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace NightmareRebalance;

// Explicit private, unloaded-runtime observation. No field, event interpreter,
// story command, campaign load or transition is constructed by this observer.
public sealed class NativeMapInspectionProbe : MonoBehaviour
{
    internal static bool Requested => Environment.GetCommandLineArgs().Contains("--reforged-map-inspection") &&
        Environment.GetCommandLineArgs().Contains("--reforged-private-startup-smoke") &&
        File.Exists(Path.Combine(Paths.GameRootPath,"PRIVATE_DO_NOT_UPLOAD.txt")) &&
        !Plugin.Options.RunCombatSelfTest.Value && !Plugin.Options.RunNativeWarSelfTest.Value;
    static readonly string[] Maps = { "vc12", "vk01", "vk02", "vk03", "vk04", "vk05", "vk07", "vk08" };
    readonly List<object> rows = new();
    readonly Stopwatch clock = Stopwatch.StartNew();
    AsyncOperationHandle<MACHIDAT>? pending;
    int index;
    bool finished;
    public NativeMapInspectionProbe(IntPtr pointer) : base(pointer) { }
    public void Update()
    {
        if(finished)return;
        try
        {
            // Do not read GRInstance here: that accessor may lazily construct the
            // abstract Chapter singleton before native boot has installed it.
            // The startup guard forbids campaign loading; inspect existing fields
            // only, without constructing a chapter or requesting its lifecycle.
            var sys=Framework.Singleton<GAME_WORK>.instance?.sys_work;
            if(Combat.State!=null || WarRuntime.Active || sys?.game_mode is 1 or 5)
                throw new InvalidOperationException("Map inspection requires unloaded launcher.");
            if(clock.ElapsedMilliseconds>45000)throw new TimeoutException("Bounded map inspection timed out.");
            if(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name!="Main")return;
            if(index==Maps.Length){Finish(null);return;}
            if(pending==null){string id=Maps[index];pending=Addressables.LoadAssetAsync<MACHIDAT>((Il2CppSystem.String)$"gsd2-classic-machi-{id}-{id}");return;}
            if(!pending.IsDone)return;
            if(pending.Status!=AsyncOperationStatus.Succeeded || pending.Result==null)throw new InvalidDataException("Original map resource unavailable: "+Maps[index]);
            var source=pending.Result;
            if(source.eventdata?.mapeventdat==null || source.eventdata.mapeventdat.Count>128 || source.map==null || source.map.Count>128)
                throw new InvalidDataException("Invalid or oversized original map structure.");
            var variants=new List<object>();
            for(int i=0;i<source.eventdata.mapeventdat.Count;i++)
            {
                var e=source.eventdata.mapeventdat[i];
                if(e==null){variants.Add(new {Variant=i,Missing=true});continue;}
                if(e.eventobj?.Length>512 || e.eventdat?.Length>512){variants.Add(new {Variant=i,BudgetExceeded=true});continue;}
                var map=e.mapno>=0&&e.mapno<source.map.Count?source.map[e.mapno]:null;
                variants.Add(new { Variant=i, e.mapno, e.okaz, e.evkaz, e.hkaz,
                    Dimensions=map==null?null:new {map.maxw,map.maxh,map.srn_kazu,Screens=map.srn_type?.Count,IndexRows=map.index?.Count,SpecialCollisionCount=map.tokusyu_atari?.Count},
                    Objects=e.eventobj?.Select(o=>new {o.otyp,o.disp,o.fpno,o.x,o.y,o.w,o.h}).ToArray(),
                    Events=e.eventdat?.Select(v=>new {v.etyp,FormLength=v.eventForm?.Length,CommandLength=v.eventCom?.Length}).ToArray(),
                    SourceFingerprint=CastleGuildRuntime.Fingerprint(e),
                    Collision=map==null?null:NativeCollisionSampler.Inspect(map,256)
                });
            }
            object? arrival = null;
            if (Maps[index] == WalkableDungeonRuntime.DungeonMapId)
            {
                var ids = MachiLoader.GetMachiIDList();
                var matches = new List<(int Area, int Town)>();
                for (int a = 0; a < ids.Count; a++)
                    for (int t = 0; t < ids[a].Count; t++)
                        if (ids[a][t] == Maps[index]) matches.Add((a, t));
                if (matches.Count != 1) throw new InvalidDataException("Ambiguous native dungeon map-table identity.");
                var d = NativeFieldMapChange.DefaultArrival(matches[0].Area, matches[0].Town);
                if (d.Variant >= source.eventdata.mapeventdat.Count || source.eventdata.mapeventdat[d.Variant] is not {} ev ||
                    ev.mapno >= source.map.Count || source.map[ev.mapno] is not {} renderMap ||
                    d.X >= renderMap.maxw || d.Y >= renderMap.maxh)
                    throw new InvalidDataException("Native default arrival does not match original map bounds.");
                arrival = new { d.Area, d.Town, d.Variant, d.X, d.Y, RenderMap = ev.mapno,
                    CanonicalNativeTable = true, BoundsChecked = true, TraversalVerified = false };
            }
            rows.Add(new {Id=Maps[index],NativeLoaded=true,FieldInitialized=false,DefaultArrival=arrival,Variants=variants,
                Sprites=source.epersondat?.Take(128).Select(p=>new {p.fp_no,Id=p.hito_opd_table?.id,Path=p.hito_opd_table?.path,Animations=p.hito_opd_table?.anime_kazu,Patterns=p.hito_opd_table?.pattern_kazu}).ToArray()});
            Addressables.Release(pending);pending=null;index++;
        }
        catch(Exception e){Finish(e.GetType().Name+": "+e.Message);}
    }
    void Finish(string? failure)
    {
        finished=true;
        string path=Path.Combine(Paths.BepInExRootPath,"ReforgedNightmare","private","map-inspection.json");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path,JsonSerializer.Serialize(new {Failure=failure,ElapsedMs=clock.ElapsedMilliseconds,Rows=rows,CampaignLoaded=false,FieldInitialized=false,RenderedAcceptance=false},new JsonSerializerOptions{WriteIndented=true}));
        if(failure==null)Plugin.Logger.LogInfo("Private native map inspection completed; no field or campaign entered.");
        else Plugin.Logger.LogError("Private native map inspection failed: "+failure);
        if(pending?.IsDone==true){Addressables.Release(pending);pending=null;}
        UnityEngine.Application.Quit();
    }
}
