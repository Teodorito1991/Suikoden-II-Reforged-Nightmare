namespace NightmareRebalance;

internal readonly record struct NativeMapDestination(int Area, int Town, int Variant, int X, int Y);

// Adapter for the original force-map-change state, not an event interpreter.
// This is unreachable while WalkableDungeonRuntime.NativeSceneReady is false.
internal static class NativeFieldMapChange
{
    internal static MAPINFO ReadInfo(int area, int town)
    {
        var table = f_data.g2_minfo_tbl;
        if (table == null || area < 0 || area >= table.Count ||
            table[area] is not {} row || town < 0 || town >= row.Length || row[town] is not {} info)
            throw new InvalidOperationException("Native map-table entry unavailable.");
        return info;
    }

    internal static NativeMapDestination DefaultArrival(int area, int town)
    {
        var info = ReadInfo(area, town);
        var arrival = new NativeMapDestination(area, town, info.mapno,
            checked(info.px * 8), checked(info.py * 8));
        Validate(arrival);
        return arrival;
    }

    static void Validate(NativeMapDestination target)
    {
        if (target.Area < 0 || target.Area >= 12 || target.Town < 0 || target.Town > sbyte.MaxValue ||
            target.Variant < 0 || target.Variant > sbyte.MaxValue ||
            target.X < 0 || target.Y < 0 || target.X > short.MaxValue || target.Y > short.MaxValue ||
            string.IsNullOrEmpty(MachiLoader.GetMachiID(target.Area, target.Town)))
            throw new InvalidOperationException("Native interior destination is invalid.");
    }

    internal static void Begin(GAME_WORK game, MACHICON field, EVENTCON events, NativeMapDestination target)
    {
        Validate(target);
        var sys = game.sys_work;
        if (sys == null || sys.mcon?.Pointer != field.Pointer || field.econ?.Pointer != events.Pointer ||
            events.mdat?.Pointer != field.mdat?.Pointer || sys.game_mode != 1 || sys.now_save != 0 ||
            field._mstep != 20 || field.loadw == 0 || field.ctyp != 0 || events.mstep != 2 ||
            EVENTCON.noScriptRunning || events.coml == null || events.coml.Any(c => c != null && c.flg != 0))
            throw new InvalidOperationException("Native map change requires the current idle field interpreter.");
        var sourceInfo = ReadInfo(field.ano, field.vno);
        var targetInfo = ReadInfo(target.Area, target.Town);
        if (sys.map_in_out_flag == null || sys.map_in_out_flag.Length < 20)
            throw new InvalidOperationException("Native map-entry scratch flags unavailable.");

        // Same original preparation and bookkeeping as ECMachiChengeBase's
        // force-change path. Never call that bytecode reader with a fake command.
        // MachiOutCom only invalidates b_townno; it does not request a transition.
        events.EMapMachiChengeFunc1();
        field.memtyp = 0;
        field.ctyp = 0;
        field._mstep = 31;
        field.ano = target.Area;
        field.vno = target.Town;
        field.mno = target.Variant;
        field.px = target.X;
        field.py = target.Y;
        if (sourceInfo.bgmno == targetInfo.bgmno && sourceInfo.seqno == targetInfo.seqno)
            sys.sndflg = 1;
        else
            events.EMapMachiChengeFunc2();
        if (sourceInfo.machino != targetInfo.machino || targetInfo.machino == 255)
            for (int i = 0; i < 20; i++) sys.map_in_out_flag[i] = 0;
        events.EventGameWorkSet(field);
        // Native MachiMain owns the fade, asset loading, EventEnd/EventInit and
        // subsequent continuation. Do not call MachiInit or alter cache owners.
    }
}
