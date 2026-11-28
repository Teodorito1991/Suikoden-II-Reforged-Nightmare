using System.Diagnostics;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace NightmareRebalance;

// One sampler per owned scan, never a static native-pointer cache. Results are
// observations of the original point-collision routine, not visibility evidence.
internal sealed class NativeCollisionSampler
{
    readonly MAP map;
    readonly BGCON bg;
    readonly Stopwatch clock=Stopwatch.StartNew();
    readonly Dictionary<(int,int),bool> points=new();
    readonly int maxCalls;
    internal int Calls {get;private set;}
    internal NativeCollisionSampler(MAP source,int callBudget=32768)
    {
        if(source.index==null || source.srn_type==null || source.srn_kazu<=0 || source.srn_kazu>32 || source.srn_type.Count!=source.srn_kazu)
            throw new InvalidDataException("Incomplete collision screens.");
        map=source;maxCalls=callBudget;
        bg=new BGCON {map=source,index=source.index,srn=new Il2CppReferenceArray<TSRN>(Enumerable.Range(0,source.srn_type.Count).Select(i=>new TSRN{sw=source.srn_type[i].w,sh=source.srn_type[i].h}).ToArray())};
    }
    internal bool Footprint(int tileX,int tileY)
    {
        int px=checked(tileX*8),py=checked(tileY*8);
        if(tileX<0 || tileY<0)return false;
        bool Point(int x,int y)
        {
            if(points.TryGetValue((x,y),out bool clear))return clear;
            if(Calls+map.srn_kazu>maxCalls || clock.ElapsedMilliseconds>2000)throw new TimeoutException("Collision scan budget exceeded.");
            clear=true;
            for(int i=0;i<map.srn_kazu;i++){Calls++;if(bg.EventMapAtariCheckF1(0,i,x,y)!=0)clear=false;}
            points[(x,y)]=clear;return clear;
        }
        if(!Point(px,py)||!Point(px,py+16)||!Point(px-7,py+16)||!Point(px+7,py+16))return false;
        if(map.tokusyu_atari!=null)foreach(var a in map.tokusyu_atari)
            if(!(a.x>px+7 || a.x+a.w<px-7 || a.y>py+22 || a.y+a.h<py))return false;
        return true;
    }
    internal static object Inspect(MAP map,int limit)
    {
        var watch=Stopwatch.StartNew();
        try
        {
            var sampler=new NativeCollisionSampler(map,8192);
            int samples=0,clear=0;
            var examples=new List<object>();
            for(int y=4;y<100 && samples<limit;y+=6)for(int x=4;x<100 && samples<limit;x+=6)
            {bool ok=sampler.Footprint(x,y);samples++;if(ok){clear++;if(examples.Count<8)examples.Add(new{x,y});}}
            return new {Samples=samples,Clear=clear,NativeCalls=sampler.Calls,ElapsedMs=watch.ElapsedMilliseconds,Examples=examples,FootprintVerifiedAgainstPlayer=false};
        }
        catch(Exception e){return new {Failure=e.GetType().Name,ElapsedMs=watch.ElapsedMilliseconds,FootprintVerifiedAgainstPlayer=false};}
    }
}
