namespace NightmareRebalance;

internal enum GuildLayout { Ledger, CommandCenter }

internal sealed record GuildMenuRow(string Title, string Note);

internal sealed record GuildMenuView(string Section, GuildMenuRow[] Rows, int Focus,
    string Title, string Area, string Description, string Reward, string Condition,
    string Status, string Confirm, string Cancel, bool Preview,
    string Breadcrumb = "", float? ProgressFraction = null, GuildLayout Layout = GuildLayout.Ledger);

internal static class GuildRebornScreen
{
    internal const float Width = 1180, Height = 670;
    internal static readonly GuildBox Heading = new(0, 0, Width, 78);
    internal static readonly GuildBox List = new(0, 92, 370, 454);
    internal static readonly GuildBox Detail = new(386, 92, 794, 454);
    internal static readonly GuildBox Footer = new(0, 560, Width, 110);
    internal const int RowsPerPage = 6;

    internal static IEnumerable<GuildBox> Panels(GuildMenuView view)
    {
        yield return Heading;
        yield return view.Layout==GuildLayout.CommandCenter?new(0,92,748,454):List;
        yield return view.Layout==GuildLayout.CommandCenter?new(764,92,416,454):Detail;
        yield return Footer;
    }
    internal static GuildBox DetailBand(GuildMenuView view) => view.Layout==GuildLayout.CommandCenter?new(778,106,388,98):new(400,106,766,101);
    internal static GuildBox RewardPlaque(GuildMenuView view) => view.Layout==GuildLayout.CommandCenter?new(784,366,376,74):new(406,359,754,78);
    internal static GuildBox ConditionBox(GuildMenuView view) => view.Layout==GuildLayout.CommandCenter?new(784,449,376,76):new(406,447,754,79);

    internal static GuildMenuView Paginate(GuildMenuView view, int pageSize = RowsPerPage)
    {
        if (view.Rows.Length <= pageSize || view.Layout==GuildLayout.CommandCenter) return view;
        int focus=Math.Clamp(view.Focus,0,view.Rows.Length-1);
        int page = focus / pageSize;
        int pages = (view.Rows.Length + pageSize - 1) / pageSize;
        return view with
        {
            Section = $"{view.Section}    {page + 1}/{pages}",
            Focus = focus % pageSize,
            Rows = view.Rows.Skip(page * pageSize).Take(pageSize).ToArray()
        };
    }

    internal static GuildBox Row(int index, int count) => new(18,144+index*66,334,62);
    internal static GuildBox Row(GuildMenuView view,int index) => view.Layout==GuildLayout.CommandCenter
        ?new(18+(index%2)*363,104+(index/2)*72,349,66):Row(index,view.Rows.Length);

    internal static float Scale(int width, int height) =>
        Math.Max(.1f, Math.Min((width - 48) / Width, (height - 48) / Height));

    internal static IReadOnlyList<GuildDrawText> Text(GuildMenuView view)
    {
        var text = new List<GuildDrawText>();
        void Add(float x, float y, float w, float h, string value, int size, string tone = "body")
        {
            if (value.Length != 0) text.Add(new(new(x,y,w,h),value,size,tone));
        }
        Add(28, 12, 740, 46, "Dunan Headquarters", 34);
        string corner = view.Preview ? "PRESENTATION PREVIEW"
            : !string.IsNullOrEmpty(view.Breadcrumb) ? view.Breadcrumb : "Castle Guild";
        Add(761, 17, 390, 40, corner, 18, "muted");
        if(view.Layout==GuildLayout.CommandCenter)
        {
            for(int i=0;i<view.Rows.Length;i++)
            {
                var row=Row(view,i);
                Add(row.X+30,row.Y+7,row.W-43,27,GuildScreenRules.Fit(view.Rows[i].Title,28,1),20,i==view.Focus?"gold":"body");
                Add(row.X+30,row.Y+36,row.W-43,24,GuildScreenRules.Fit(view.Rows[i].Note,36,1),15,NoteTone(view.Rows[i].Note));
            }
            Add(790,115,360,40,view.Title,27,"gold");
            Add(790,162,360,43,view.Area,18);
            Add(790,223,360,127,view.Description,20);
            Add(800,375,340,56,view.Reward,18,"gold");
            Add(800,457,340,65,view.Condition,17,"muted");
        }
        else
        {
            Add(27,104,320,31,view.Section,20,"gold");
            for(int i=0;i<view.Rows.Length;i++)
            {
                var row=Row(i,view.Rows.Length);
                Add(row.X+30,row.Y+3,row.W-42,30,GuildScreenRules.Fit(view.Rows[i].Title,32,1),21,i==view.Focus?"gold":"body");
                Add(row.X+30,row.Y+34,row.W-42,23,GuildScreenRules.Fit(view.Rows[i].Note,39,1),15,NoteTone(view.Rows[i].Note));
            }
            Add(414,114,736,45,view.Title,31);
            Add(415,165,733,43,view.Area,21,"gold");
            Add(415,226,730,123,view.Description,22);
            Add(425,369,710,62,view.Reward,21,"gold");
            Add(425,455,710,67,view.Condition,18,"muted");
        }
        Add(29,575,1120,45,view.Status,20);
        string pageHint=view.Rows.Length>1?"     Left / Right  Fast browse":"";
        Add(29,630,1120,28,$"Up / Down  Select{pageHint}     Confirm  {view.Confirm}     Cancel  {view.Cancel}",17,"gold");
        return text;
    }

    internal static string NoteTone(string note)
    {
        if (string.IsNullOrEmpty(note)) return "muted";
        if (note.Contains("★", StringComparison.Ordinal) ||
            note.Contains("✓", StringComparison.Ordinal) ||
            note.Contains("Completed", StringComparison.OrdinalIgnoreCase) ||
            note.Contains("In your party", StringComparison.OrdinalIgnoreCase) ||
            note.Contains("Ready", StringComparison.OrdinalIgnoreCase) ||
            note.Contains("Marshal", StringComparison.OrdinalIgnoreCase) ||
            note.Contains("General", StringComparison.OrdinalIgnoreCase))
            return "success";
        if (note.Contains("Unavailable", StringComparison.OrdinalIgnoreCase) ||
            note.Contains("Locked", StringComparison.OrdinalIgnoreCase) ||
            note.Contains("Disabled", StringComparison.OrdinalIgnoreCase) ||
            note.Contains("OFF", StringComparison.Ordinal))
            return "alert";
        return "muted";
    }
}
