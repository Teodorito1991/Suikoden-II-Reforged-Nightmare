using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace NightmareRebalance;

internal enum TreasureRarity { Common, Uncommon, Rare, Exceptional }
internal sealed class TreasureItem
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public int Kind { get; set; }
    public int Number { get; set; }
    public int UseCount { get; set; }
    public int MinimumTier { get; set; }
    public int NativeValue { get; set; }
    public string Signature { get; set; } = "";
}
internal sealed class TreasureRegion
{
    public string FieldId { get; set; } = "";
    public string Name { get; set; } = "";
    public string TableId { get; set; } = "";
    public int[] WalkingVariants { get; set; } = Array.Empty<int>();
}
internal sealed class TreasureProfile
{
    public string MonsterId { get; set; } = "";
    public string Name { get; set; } = "";
    public string TableId { get; set; } = "";
    public int Tier { get; set; }
    public string Theme { get; set; } = "";
    public string[][] Rewards { get; set; } = Array.Empty<string[]>();
    public double[] Weights { get; set; } = new[] { .30, .12, .04, .01 };
    internal string Key => TableId + "/" + MonsterId;
}
internal sealed class TreasureCatalogue
{
    public int SchemaVersion { get; set; } = 1;
    public TreasureItem[] Items { get; set; } = Array.Empty<TreasureItem>();
    public TreasureRegion[] Regions { get; set; } = Array.Empty<TreasureRegion>();
    public TreasureProfile[] Profiles { get; set; } = Array.Empty<TreasureProfile>();
}
internal sealed record TreasureOffer(string ProfileKey, string MonsterId, string ItemId, TreasureRarity Rarity);

internal sealed class TreasureJournalEntry
{
    public int Defeated { get; set; }
    public HashSet<string> Obtained { get; set; } = new(StringComparer.Ordinal);
    internal TreasureJournalEntry Clone() => new() { Defeated=Defeated, Obtained=Obtained==null?new(StringComparer.Ordinal):new(Obtained,StringComparer.Ordinal) };
}

// One weighted opportunity per victory, never one roll per enemy or reward callback.
// Four weights share one distribution with an explicit no-offer remainder.
internal static class TreasureRules
{
    // Explicit normal-inventory namespace, independent of display names/prices.
    // No plot tools, hammers, recipes, food/trade tables or fixed character runes.
    internal static bool ItemIdentityAllowed(int kind,int number) => kind switch {
        0 => number is >=1 and <=27 or 30 or 34,
        1 => number is >=1 and <=87,
        2 => number is >=1 and <=10 or 12 or 16 or 17 or >=19 and <=31 or >=65 and <=88 or >=92 and <=103,
        _ => false };
    internal static string Hash(string canonical) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(canonical)));
    internal static double SafeMultiplier(double value) => double.IsFinite(value) && value is >= 0 and <= 5 ? value : 1;
    internal static double[] Weights(TreasureProfile p, double rate, double rare, double exceptional, double elite)
    {
        rate = SafeMultiplier(rate); rare = SafeMultiplier(rare); exceptional = SafeMultiplier(exceptional);
        elite = double.IsFinite(elite) ? Math.Clamp(elite, 1, 2) : 1;
        var w = new double[4];
        for (int i = 0; i < 4; i++)
            w[i] = p.Rewards[i].Length == 0 ? 0 : p.Weights[i] * rate * (i == 2 ? rare * elite : i == 3 ? exceptional * elite : 1);
        // Even aggressive configuration retains a no-treasure outcome, without
        // independently rolling categories or making a crowded formation richer.
        double total = w.Sum(); if (total > .90) for (int i = 0; i < 4; i++) w[i] *= .90 / total;
        return w;
    }
    internal static TreasureOffer? Roll(TreasureProfile p, double roll, int choice, double rate = 1, double rare = 1, double exceptional = 1, double elite = 1)
    {
        if (!double.IsFinite(roll) || roll < 0 || roll >= 1 || choice < 0) return null;
        var w = Weights(p, rate, rare, exceptional, elite); double edge = 0;
        for (int i = 0; i < 4; i++)
        {
            edge += w[i];
            if (roll < edge) return new(p.Key, p.MonsterId, p.Rewards[i][choice % p.Rewards[i].Length], (TreasureRarity)i);
        }
        return null;
    }
    internal static TreasureOffer Bias(TreasureCatalogue c,TreasureProfile p,TreasureOffer offer,ApexAffix affix,int choice)
    {
        var pool=p.Rewards[(int)offer.Rarity].Select(id=>c.Items.Single(i=>i.Id==id)).ToArray();
        var preferred=pool.Where(i=>affix switch {
            ApexAffix.Armored => i.Kind==1,
            ApexAffix.WardBlessed => i.Kind==2&&i.Number<=17 || i.Kind==1&&i.Number is 23 or 31 or 76 or 77 or 78 or 80,
            ApexAffix.Frenzied => i.Kind==2&&i.Number is 19 or 20 or 21 or 22 or 23 or 24 or 25 or 26 or 27 or 28 or 29 or 30 or 31 or 65 or 66 or 67 or 82 or 84 or 87 or 88 or 92 or 95 or 98 || i.Kind==1&&i.Number is 51 or 53 or 68 or 82,
            ApexAffix.Golden => i.NativeValue==pool.Max(x=>x.NativeValue), _=>false }).ToArray();
        return preferred.Length==0?offer:offer with{ItemId=preferred[Math.Abs(choice%preferred.Length)].Id};
    }
    internal static TreasureCatalogue Parse(string json)
    {
        if (json.Length > 2_000_000) throw new JsonException("Treasure catalogue too large.");
        var c = JsonSerializer.Deserialize<TreasureCatalogue>(json) ?? throw new JsonException("Missing treasure catalogue.");
        if (c.SchemaVersion != 1 || c.Items is not { Length: > 0 and <= 180 } || c.Regions is not { Length: > 0 and <= 100 } || c.Profiles is not { Length: > 0 and <= 500 }) throw new JsonException("Treasure schema/count.");
        if (c.Items.Select(x=>x.Id).Distinct().Count()!=c.Items.Length || c.Items.Select(x=>(x.Kind,x.Number)).Distinct().Count()!=c.Items.Length || c.Regions.Select(x=>x.TableId).Distinct().Count()!=c.Regions.Length || c.Profiles.Select(x=>x.Key).Distinct().Count()!=c.Profiles.Length) throw new JsonException("Duplicate treasure identity.");
        foreach (var item in c.Items)
            if (string.IsNullOrWhiteSpace(item.Id) || string.IsNullOrWhiteSpace(item.Name) || !ItemIdentityAllowed(item.Kind,item.Number) || ((item.UseCount>>4)&7)!=item.Kind || (item.Kind==0?(item.UseCount&15) is < 1 or > 9:(item.UseCount&15)!=0) || item.MinimumTier is < 1 or > 5 || item.NativeValue < 0 || item.Signature.Length != 64 || !item.Signature.All(Uri.IsHexDigit)) throw new JsonException("Invalid audited item.");
        foreach (var region in c.Regions)
            if (region.FieldId.Length!=4 || region.TableId!=region.FieldId+"_00" || string.IsNullOrWhiteSpace(region.Name) || region.WalkingVariants is not { Length: > 0 } || region.WalkingVariants.Any(v=>v<0 || v>255) || region.WalkingVariants.Distinct().Count()!=region.WalkingVariants.Length) throw new JsonException("Invalid region.");
        foreach (var p in c.Profiles)
        {
            if (!c.Regions.Any(r=>r.TableId==p.TableId) || string.IsNullOrWhiteSpace(p.MonsterId) || string.IsNullOrWhiteSpace(p.Name) || p.Tier is < 1 or > 5 || p.Rewards?.Length!=4 || p.Weights?.Length!=4 || p.Weights.Any(w=>!double.IsFinite(w)||w<0||w>1) || p.Weights.Sum()>.90) throw new JsonException("Invalid treasure profile.");
            foreach (var pool in p.Rewards)
                if (pool==null || pool.Length>8 || pool.Distinct().Count()!=pool.Length || pool.Any(id=>!c.Items.Any(i=>i.Id==id&&i.MinimumTier<=p.Tier))) throw new JsonException("Unverified or out-of-progression treasure.");
        }
        return c;
    }
    internal static string[] DiscoveryLines(TreasureCatalogue c, TreasureProfile p, IReadOnlySet<string>? discovered)
    {
        var lines = new List<string>();
        for(int i=0;i<4;i++)
        {
            var pool=p.Rewards[i];int known=pool.Count(id=>discovered?.Contains(id)==true);
            string values=pool.Length==0?"—":string.Join(", ",pool.Select(id=>discovered?.Contains(id)==true?c.Items.Single(x=>x.Id==id).Name:"???"));
            lines.Add($"{(TreasureRarity)i} ({known}/{pool.Length}): {values}");
        }
        return lines.ToArray();
    }
}

internal sealed class TreasureReceipt
{
    internal bool Attempted, Prepared, PayoutStarted, Received;
    internal TreasureOffer? Offer;
    internal bool Accept(bool exactOwner, bool exactItem, bool inventoryIncreased)
    {
        if (!Attempted || !Prepared || !PayoutStarted || Offer==null || Received || !exactOwner || !exactItem || !inventoryIncreased) return false;
        Received=true;return true;
    }
}
