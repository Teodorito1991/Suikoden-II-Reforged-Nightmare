using UnityEngine;
using System.Diagnostics;
using System.Runtime.InteropServices;
namespace NightmareRebalance;
// Existing explicit-rectangle renderer used by the native-talk castle Guild.
public sealed class HuntGuildOverlay:MonoBehaviour
{
 readonly Stopwatch timer=Stopwatch.StartNew();
 Font? fallbackFont;readonly Dictionary<int,GUIStyle> styles=new();bool faulted;readonly StableHotkeyEdge request=new(),scannerKey=new(),helpKey=new(),bestiaryKey=new(),cleanHudKey=new();
 bool smokeExitRequested,smokeCapturePending;
 int smokeCaptureFrame;
 HuntDefinition? fieldOffer;
 long warSummaryAt=-1000;string warObjective="",warProgress="";
 int smokeScreen,smokePaints;
 int smokeGuiCalls,smokeLayouts,smokeRepaints;long smokeDiagnosticAt=-1;
 long nextCaptureAt=-1;
 static readonly (GuildPage Page,int Focus,int Drill,string File,bool FieldOffer)[] SmokeScreens =
 {
  (GuildPage.Services,1,0,"01-command-center.png",false),
  (GuildPage.ArmyCommand,0,0,"02-army-command.png",false),
  (GuildPage.Training,2,0,"03-native-drills.png",false),
  (GuildPage.Training,1,6,"04-custom-skirmishes.png",false),
  (GuildPage.Difficulty,0,7,"05-scenario-standard.png",false),
  (GuildPage.Difficulty,1,7,"06-scenario-veteran.png",false),
  (GuildPage.Quartermaster,0,0,"07-quartermaster-supplies.png",false),
  (GuildPage.CastleDevelopment,0,0,"08-castle-development.png",false),
  (GuildPage.PurchaseConfirm,0,0,"09-confirm-exchange.png",false),
  (GuildPage.Hunts,2,0,"10-hunt-contract.png",false),
  (GuildPage.Echoes,0,0,"11-hall-locked.png",false),
  (GuildPage.EchoDifficulty,1,5,"12-hall-nightmare.png",false),
  (GuildPage.TreasureRegions,1,0,"13-hunting-grounds.png",false),
  (GuildPage.TreasureJournal,0,0,"14-treasure-journal.png",false),
  (GuildPage.Status,0,0,"15-contract-report.png",false),
  (GuildPage.Codex,7,0,"16-archives.png",false),
  (GuildPage.Expeditions,2,0,"17-expedition-board.png",false)
 };
 [DllImport("user32.dll")]static extern short GetAsyncKeyState(int key);
 [DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(IntPtr window,out uint process);
 public HuntGuildOverlay(IntPtr p):base(p){}
 public void Update()
 {
  if(HuntGuildRuntime.RenderSmoke)
  {
   UpdateRenderSmoke();
   return;
  }
  if(!faulted)
  {
   GetWindowThreadProcessId(GetForegroundWindow(),out uint fg);
   bool focusedApp=fg==(uint)Environment.ProcessId;
   short f2=GetAsyncKeyState(0x71);
   if(cleanHudKey.Poll(focusedApp,(f2&0x8000)!=0,(f2&1)!=0,timer.ElapsedMilliseconds))
    Reforged2Runtime.ToggleCleanHud();
   short f3=GetAsyncKeyState(0x72);
   if(helpKey.Poll(focusedApp,(f3&0x8000)!=0,(f3&1)!=0,timer.ElapsedMilliseconds))
    Reforged2Runtime.ToggleHelpCard();
   short f5=GetAsyncKeyState(0x74);
   if(bestiaryKey.Poll(focusedApp,(f5&0x8000)!=0,(f5&1)!=0,timer.ElapsedMilliseconds))
    Reforged2Runtime.ToggleBestiary();
   if(Combat.State is {Ready:true})
   {
    short f4=GetAsyncKeyState(0x73);
    if(scannerKey.Poll(focusedApp,(f4&0x8000)!=0,(f4&1)!=0,timer.ElapsedMilliseconds))
     Reforged2Runtime.ToggleScanner();
   }
  }
  fieldOffer=null;
  if(!faulted&&CastleGuildRuntime.Config.EnableFieldReissue&&!HuntGuildRuntime.Visible)
  {
   try
   {
    if(HuntGuildRuntime.NativeMainContext)fieldOffer=CastleGuildRuntime.LocalOffer(HuntGuildRuntime.CommandOwner);
   }
   catch(Exception e){Plugin.Debug("Local contract prompt unavailable: "+e.GetType().Name);}
  }
  if(!faulted)GuildVisualResources.Poll();
  if(faulted||(!CastleGuildRuntime.Modal&&
      (!HuntGuildRuntime.Config.EnableSelector||!Plugin.Options.EnableDeveloperTools.Value)))return;
  try{
   if(CastleGuildRuntime.Modal&&!CastleGuildRuntime.Context)CastleGuildRuntime.Close(false);
   if(HuntGuildRuntime.Visible&&!HuntGuildRuntime.Context&&!HuntGuildRuntime.Preview)HuntGuildRuntime.Visible=false;
   if(CastleGuildRuntime.Modal)return;
   GetWindowThreadProcessId(GetForegroundWindow(),out uint foreground);bool focused=foreground==(uint)Environment.ProcessId;
   short rv=GetAsyncKeyState(0x34);if(request.Poll(focused&&HuntGuildRuntime.Visible,(rv&0x8000)!=0,(rv&1)!=0,timer.ElapsedMilliseconds))HuntGuildRuntime.Requests(!HuntRuntime.Config.EnableExperimentalHunt);
  }catch(Exception e){faulted=true;HuntGuildRuntime.RenderFailed(e);}
 }

 void UpdateRenderSmoke()
 {
  if(smokeExitRequested)return;
  try
  {
   // An inactive desktop can tick Update without presenting GUI repaint events.
   // Keep the copied graphics process running in background, and distinguish
   // resource readiness from a render surface that never repaints.
   Application.runInBackground=true;
   if(timer.ElapsedMilliseconds-smokeDiagnosticAt>=10000)
   {
    smokeDiagnosticAt=timer.ElapsedMilliseconds;
    Plugin.Logger.LogInfo($"Guild preview state: GUI={smokeGuiCalls}, layout={smokeLayouts}, repaint={smokeRepaints}, captures={smokeScreen}, next={nextCaptureAt}, ready={GuildVisualResources.Ready}, enabled={enabled}, active={gameObject.activeInHierarchy}, GUILayout={useGUILayout}.");
   }
   if(faulted||GuildVisualResources.Failed||timer.ElapsedMilliseconds>(nextCaptureAt<0?90000:120000))
    throw new InvalidOperationException($"Preview incomplete: GUI={smokeGuiCalls}/layout={smokeLayouts}/repaint={smokeRepaints}; {smokePaints} drawn passes, {smokeScreen}/{SmokeScreens.Length} captures, resourcesReady={GuildVisualResources.Ready}, scene={UnityEngine.SceneManagement.SceneManager.GetActiveScene().name}.");
   if(nextCaptureAt<0&&timer.ElapsedMilliseconds>=3000&&
       UnityEngine.SceneManagement.SceneManager.GetActiveScene().name=="Main"&&
       GuildVisualResources.Poll()&&GuildVisualResources.Ready)
   {
    // The launcher can reapply its saved display mode after processing Unity's
    // command line. Select the requested copied-preview framebuffer only after
    // its original assets are ready; never alter a production session's mode.
    var arguments=Environment.GetCommandLineArgs();
    int Requested(string flag,int fallback){int i=Array.IndexOf(arguments,flag);return i>=0&&i+1<arguments.Length&&int.TryParse(arguments[i+1],out int value)&&value is >=480 and <=7680?value:fallback;}
    int width=Requested("-screen-width",Screen.width),height=Requested("-screen-height",Screen.height);
    if(width!=Screen.width||height!=Screen.height)Screen.SetResolution(width,height,FullScreenMode.Windowed);
    Directory.CreateDirectory(HuntGuildRuntime.CaptureDirectory!);
    nextCaptureAt=timer.ElapsedMilliseconds+2000;
   }
   // A screenshot is fulfilled after rendering. Keep the same view throughout
   // all repaint calls and the following frames; never advance inside OnGUI.
   if(smokeCapturePending && Time.frameCount>smokeCaptureFrame+2)
   {
    smokeCapturePending=false;smokeScreen++;nextCaptureAt=timer.ElapsedMilliseconds+700;
   }
   if(smokeScreen!=SmokeScreens.Length||timer.ElapsedMilliseconds<nextCaptureAt||
       !SmokeScreens.All(s=>new FileInfo(Path.Combine(HuntGuildRuntime.CaptureDirectory!,s.File)) is {Exists:true,Length:>0}))return;
   Plugin.Logger.LogInfo($"Guild render smoke PASS: {smokePaints} repaint passes; {smokeScreen} PNGs at {Screen.width}x{Screen.height}; original frame, cursor and font loaded.");
  }
  catch(Exception e){Plugin.Logger.LogError("Guild render smoke FAILED: "+e.Message);}
  smokeExitRequested=true;
  UnityEngine.Application.Quit();
 }
 public void OnDestroy()
 {
  if(frameStyle!=null){frameStyle.normal.background=null;frameStyle=null;}
  ReleaseGradients();
  foreach(var style in styles.Values)style.font=null;styles.Clear();GuildVisualResources.Release();
  if(fallbackFont!=null)UnityEngine.Object.Destroy(fallbackFont);fallbackFont=null;
  if(HuntGuildRuntime.RenderSmoke)Plugin.Logger.LogInfo($"Guild render cleanup: original asset loads={GuildVisualResources.Loads}, releases={GuildVisualResources.Releases}.");
 }
 GUIStyle Style(int size)
 {
  if(!styles.TryGetValue(size,out var style)){style=new GUIStyle{fontSize=size,wordWrap=false,alignment=TextAnchor.UpperLeft,richText=false};style.normal.textColor=Color.white;styles[size]=style;}
  if(GuildVisualResources.Font!=null)style.font=GuildVisualResources.Font;
  else{if(fallbackFont==null)fallbackFont=Font.CreateDynamicFontFromOSFont("Georgia",22);style.font=fallbackFont;}
  return style;
 }
 static Color Tone(string tone)=>tone switch
 {
  "gold" => new Color(1,.88f,.54f),
  "success" => new Color(.54f,.94f,.68f),
  "alert" => new Color(.98f,.62f,.44f),
  "muted" => new Color(.76f,.82f,.86f),
  _ => new Color(.98f,.96f,.90f)
 };
 static Texture2D? windowGradTex,rowGradTex,plaqueGradTex;
 static Texture2D MakeVerticalGradient(Color top,Color mid,Color bottom)
 {
  var tex=new Texture2D(1,32,TextureFormat.RGBA32,false);
  // These are renderer-owned objects. IL2CPP cannot see managed static roots
  // during native scene asset collection; release them explicitly on destruction.
  tex.hideFlags=HideFlags.HideAndDontSave;
  tex.wrapMode=TextureWrapMode.Clamp;
  for(int y=0;y<32;y++)
  {
   float t=y/31f;
   Color c=t<0.5f?Color.Lerp(bottom,mid,t*2f):Color.Lerp(mid,top,(t-0.5f)*2f);
   tex.SetPixel(0,y,c);
  }
  tex.Apply(false,false);
  return tex;
 }
 static void EnsureGradients()
 {
  if(!windowGradTex)windowGradTex=MakeVerticalGradient(new Color(.11f,.23f,.52f,.96f),new Color(.07f,.15f,.36f,.97f),new Color(.035f,.075f,.20f,.98f));
  if(!rowGradTex)rowGradTex=MakeVerticalGradient(new Color(.24f,.40f,.72f,.95f),new Color(.17f,.29f,.55f,.95f),new Color(.11f,.19f,.39f,.95f));
  if(!plaqueGradTex)plaqueGradTex=MakeVerticalGradient(new Color(.20f,.17f,.09f,.72f),new Color(.14f,.12f,.07f,.76f),new Color(.09f,.08f,.05f,.80f));
 }
 static void ReleaseGradients()
 {
  if(windowGradTex)UnityEngine.Object.Destroy(windowGradTex);
  if(rowGradTex)UnityEngine.Object.Destroy(rowGradTex);
  if(plaqueGradTex)UnityEngine.Object.Destroy(plaqueGradTex);
  windowGradTex=rowGradTex=plaqueGradTex=null;
 }
 static void Fill(Rect r,Color c){GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,false);GUI.color=Color.white;}
 static Rect ToRect(GuildBox b,float x,float y,float scale)=>new(x+b.X*scale,y+b.Y*scale,b.W*scale,b.H*scale);
 static GUIStyle? frameStyle;
 static void Window(Rect r)
 {
  EnsureGradients();
  // Soft Suikoden II drop shadow behind window
  Fill(new Rect(r.x+4,r.y+5,r.width,r.height),new Color(0,0,0,.48f));
  // Guaranteed opaque Suikoden II deep-navy backing so native UI never bleeds through
  Fill(new Rect(r.x+4,r.y+4,r.width-8,r.height-8),new Color(.04f,.09f,.24f,.96f));
  // Classic Suikoden II royal-blue vertical gradient backing
  GUI.color=Color.white;
  GUI.DrawTexture(r,windowGradTex!,ScaleMode.StretchToFill,true);
  // Subtle antique-gold inner trim line
  var goldTrim=new Color(.86f,.73f,.42f,.42f);
  Fill(new Rect(r.x+6,r.y+6,r.width-12,1),goldTrim);
  Fill(new Rect(r.x+6,r.y+r.height-7,r.width-12,1),goldTrim);
  var f=GuildVisualResources.Frame;
  if(f==null){Fill(new Rect(r.x,r.y,r.width,2),new Color(.9f,.86f,.70f));Fill(new Rect(r.x,r.y+r.height-2,r.width,2),new Color(.9f,.86f,.70f));Fill(new Rect(r.x,r.y,2,r.height),new Color(.9f,.86f,.70f));Fill(new Rect(r.x+r.width-2,r.y,2,r.height),new Color(.9f,.86f,.70f));return;}
  if(frameStyle==null){frameStyle=new GUIStyle();frameStyle.border=new RectOffset(27,27,30,24);}
  frameStyle.normal.background=f.texture;
  GUI.Label(r,"",frameStyle);
 }
 static readonly GuildMenuRow[] Services =
 {
  new("Hunt Contracts", "Quarries and Guild reports"),
  new("Army Command", "Drills, skirmishes and officers"),
  new("Guild Status", "Report or withdraw your contract"),
  new("Party Strategy", "Recruits, runes and Star Bonds"),
  new("Hall of Echoes", "Original and Nightmare memories"),
  new("Archives", "Talents, Honors and treasures"),
  new("Quartermaster", "Supplies, runes and growth stones"),
  new("Secret Trials", "Spire and optional challenges"),
  new("Castle Development", "Permanent army improvements"),
  new("Expeditions", "Discover the world beyond the castle"),
  new("Leave", "Return to the castle")
 };
 static readonly GuildMenuRow[] Drills = new[]
 {
  new GuildMenuRow("War 1", "Introductory native drill"),
  new GuildMenuRow("Fort Defense", "Mercenary Fortress · War 2"),
  new GuildMenuRow("Commander Rout", "War 1 · full allied control"),
  new GuildMenuRow("War 3", "Muse battlefield"),
  new GuildMenuRow("War 6", "Historical extended scenario"),
  new GuildMenuRow("War 13", "Historical extended scenario")
 }.Concat(Reforged2Rules.Skirmishes.Select(s=>new GuildMenuRow(s.Name,s.Subtitle))).ToArray();
 GuildMenuView? cachedMenuView;GuildPage cachedPage;int cachedFocus,cachedDrill;bool cachedPreview,cachedDeveloper;string cachedStatus="";long cachedMenuAt=-1000;
 [Il2CppInterop.Runtime.Attributes.HideFromIl2Cpp]
 GuildMenuView MenuView(GuildPage page,int focus,int drill,bool preview,bool developer)
 {
  // Layout and Repaint share this model. Native menu input is handled separately;
  // a focus/page/status change invalidates immediately, idle metrics at 150 ms.
  string stamp=CastleGuildRuntime.Status;
  if(page!=GuildPage.LucaParties&&cachedMenuView!=null&&cachedPage==page&&cachedFocus==focus&&cachedDrill==drill&&cachedPreview==preview&&cachedDeveloper==developer&&cachedStatus==stamp&&timer.ElapsedMilliseconds-cachedMenuAt<150)return cachedMenuView;
  cachedPage=page;cachedFocus=focus;cachedDrill=drill;cachedPreview=preview;cachedDeveloper=developer;cachedStatus=stamp;cachedMenuAt=timer.ElapsedMilliseconds;
  return cachedMenuView=Model(page,focus,drill,preview,developer);
 }

 [Il2CppInterop.Runtime.Attributes.HideFromIl2Cpp]
 GuildMenuView Model(GuildPage page, int focus, int drillIndex, bool preview, bool developer)
 {
  var state = CastleGuildRuntime.Quest.State;
  string status = preview ? "Presentation preview" : CastleGuildRuntime.Status;
  if(!preview && (ArmyProgressionRuntime.Enabled || ArmyProgressionRuntime.SynergyEnabled) && ArmyProgressionRuntime.PersistenceNotice.Length!=0)
   status=ArmyProgressionRuntime.PersistenceNotice;
  string back = developer ? "F10 closes" : page == GuildPage.Services ? "Close" : "Back";
  if(page==GuildPage.Expeditions)return ExpeditionRuntime.View(focus,preview,status,back);
  if (developer) status = HuntGuildRuntime.Message;

  if (page == GuildPage.Services)
  {
   focus=Math.Clamp(focus,0,Services.Length-1);
   var ledger=ArmyProgressionRuntime.Current;
   var rank=Reforged2Rules.HunterRankForClears(ledger.HuntsCompleted);
   var row=Services[focus];
   string contract=preview?"Sun King's Retinue · awaiting report":CastleGuildRuntime.QuestSummary;
   string note=row.Note;
   if(focus==4&&!preview&&!HallFirstContact.Available)note="Hall is disabled in this configuration.";
   return new("COMMAND CENTER",Services,focus,row.Title,
       $"{Reforged2Rules.HunterRankTitle(rank)} · {ledger.Commendations} Commendations",
       note+"\n\n"+contract,
       $"{ledger.Commanders.Count} commanders · {ledger.CastleUpgrades?.Count??0}/{Reforged2Rules.CastleUpgrades.Length} castle upgrades",
       $"Hunts reported: {ledger.HuntsCompleted}\nHall records: {ledger.HallRecords?.Count??0} · Save normally to keep progress.",
       status,focus==Services.Length-1?"Leave":"Open",back,preview,GuildMenuNavigation.Breadcrumb(page),Layout:GuildLayout.CommandCenter);
  }
  if(page==GuildPage.ArmyCommand)
  {
   var led=ArmyProgressionRuntime.Current;
   var rows=new[]{
    new GuildMenuRow("Native Drills","Four original scenario exercises"),
    new GuildMenuRow("Custom Skirmishes","Ten objectives · original battlefields"),
    new GuildMenuRow("Commander Roster",$"{led.Commanders.Count} officers · XP and doctrines"),
    new GuildMenuRow("War Squads","Branches and officer synergies"),
    new GuildMenuRow("Army Stance",Reforged2Rules.StanceTitle(ArmyProgressionRuntime.ActiveStance)),
    new GuildMenuRow("Drill Directive",ArmyProgressionRules.DirectiveTitle(ArmyProgressionRuntime.ActiveDirective)),
    new GuildMenuRow("Battle Conditions",Reforged2Rules.MutatorTitle(ArmyProgressionRuntime.ActiveMutator)),
    new GuildMenuRow("Campaign Chronicle","Export your current army record")};
   focus=Math.Clamp(focus,0,rows.Length-1);
   string desc=focus switch{
    0=>"Train on completed story battlefields using their original armies. Standard and supported Veteran tactics are selectable before entry.",
    1=>"Choose a defined tactical objective on an original War 1, 2 or 3 battlefield. Native movement, attacks, commands and graphics remain in charge.",
    2=>"Inspect earned commander XP, next-rank progress and doctrine choices. Compatible original story wars reuse earned commander improvements.",
    3=>"Review known officers and choose supported training branches. Original scenario forces are retained; this does not invent recruited commanders or replace story-war parties.",
    4=>Reforged2Rules.StanceDescription(ArmyProgressionRuntime.ActiveStance),
    5=>ArmyProgressionRules.DirectiveDescription(ArmyProgressionRuntime.ActiveDirective),
    6=>Reforged2Rules.MutatorDescription(ArmyProgressionRuntime.ActiveMutator),
    _=>"Export a readable chronicle of this campaign's earned progress. No original save or campaign event is changed by the export."};
   string act=focus switch{4=>"Cycle stance",5=>"Cycle directive",6=>"Cycle condition",7=>"Export",_=>"Open"};
   return GuildRebornScreen.Paginate(new("ARMY COMMAND",rows,focus,rows[focus].Title,
       $"{led.TotalDrillsWon} drills won · {led.Commendations} Commendations",desc,
       "Earn XP and Commendations through qualifying completed objectives.",
       "Original recruitment, battlefield access and training safety guards still apply.",status,act,back,preview));
  }

  if(page==GuildPage.LucaParties)return HallLucaSession.View(focus);
  if(page==GuildPage.SpoilerWarning)return HallSpoilerMode.View(focus,Plugin.Options.UnlockAllBosses.Value,preview);

  if (page == GuildPage.Echoes)
  {
   if(preview)
    return HallPresentation.View(focus,index=>index!=0,_=>true,
        "Preview · Sample availability, not a campaign observation.",back,true);
   if(!developer&&HallFirstContact.Available)
    return HallPresentation.View(focus,HallAvailability.Unlocked,HallAvailability.Configured,
        HallAvailability.Reason(focus),back,false,Plugin.Options.UnlockAllBosses.Value,ArmyProgressionRuntime.HallMedalFor);
   return new("HALL OF ECHOES",new[]{new GuildMenuRow("Boss rematches","Unavailable")},0,
       "Hall of Echoes","Unavailable","Enable the Hall in settings to recall your story memories.",
       "","",status,"Back",back,false);
  }

  if(page==GuildPage.EchoDifficulty)
  {
   int echo=preview?drillIndex:CastleGuildRuntime.Menu.Echo;
   var echoView = HallPresentation.Difficulty(echo,focus,preview||HallAvailability.Unlocked(echo),
       preview||HallAvailability.Configured(echo),preview||HallNightmareRuntime.CanSelect(echo),
       preview||Plugin.Options.EnableNightmareStoneRewards.Value,preview,preview?"":CastleGuildRuntime.Status);
   if (!preview)
   {
    int[] party = StarBondRuntime.FieldParty();
    int bonds = StarBondRules.Catalogue.Count(b => StarBondRules.Includes(b, party));
    string ready = GuildPresentation.ReadinessStrip(StarBondRuntime.PartyAverageLevel(), bonds, ArmyProgressionRuntime.Current.MoraleBonusCharges);
    echoView = echoView with { Condition = echoView.Condition + "\n" + ready };
   }
   return echoView;
  }

  if (page == GuildPage.Strategy)
  {
   var bonds = StarBondRules.Catalogue;
   int[] party = preview ? new[]{7,8,30,26,33,32} : StarBondRuntime.FieldParty();
   bool enabled = preview || Plugin.Options.EnableStarBonds.Value &&
       DifficultyProvenance.AllowedForFeature(out _, out _);
   string Availability(StarBond bond) => !enabled ? "Unavailable" :
       StarBondRules.Includes(bond,party) ? "In your party" : "Other combination";
   var rows = bonds.Select(bond => new GuildMenuRow(bond.Title, Availability(bond))).ToArray();
   var selected = bonds[focus];
   return GuildRebornScreen.Paginate(new("PARTY STRATEGY", rows, focus, selected.Title, selected.Partners,
       selected.Trigger, selected.Effect, "Normal battles without scripted commands.\nAll partners must be able to act.",
       enabled ? status : "Star Bonds are disabled or unavailable at this difficulty.", "Back", back, preview));
  }

  if (page == GuildPage.Status)
  {
   if(preview)return new("GUILD STATUS",new[]{new GuildMenuRow("Report completion","Spoils already paid")},
       0,"Sun King's Retinue","Completed · Awaiting report",
       "Return your report to the Guild. You can take the contract again once the report is recorded.",
       "", "Contracts last until a save is loaded or the game is restarted.", status,"Report completion",back,true);
   string action = state == GuildQuestState.AwaitingReport ? "Report completion" :
       state == GuildQuestState.Accepted ? "Withdraw contract" : "Back";
   string id = CastleGuildRuntime.Contract ?? CastleGuildRuntime.Quest.LastReportedId ?? "";
   string title = id.Length == 0 ? "No active contract" : GuildScreenRules.Card(id).Name;
   return new("GUILD STATUS", new[] { new GuildMenuRow(action, "") }, 0, title,
       GuildPresentation.State(state), CastleGuildRuntime.QuestSummary, "",
       "Contracts last until a save is loaded or the game is restarted.", status, action, back, preview);
  }

  if (page == GuildPage.Hunts)
  {
   var defs = HuntRuntime.BrowseOrder;
   if(defs.Length==0)
    return new("HUNT CONTRACTS",new[]{new GuildMenuRow("Unavailable","")},0,
        "Contracts unavailable","","The Guild could not load its contract definitions.","","",status,"Unavailable",back,preview);
   focus=Math.Clamp(focus,0,defs.Length-1);
   var definition = defs[focus];
   var card = GuildScreenRules.Card(definition.Id);
   var setting = HuntRuntime.Settings(definition);
   bool enabled = HuntRuntime.Config.EnableExperimentalHunt && CombatReforgedRuntime.Config.Enabled;
   bool normal = preview || DifficultyProvenance.AllowedForFeature(out _, out _);
   var rows = defs.Select(d => new GuildMenuRow(d.Name, $"Tier {GuildScreenRules.Card(d.Id).Tier} · "+GuildPresentation.Availability(state, d.Id,
       CastleGuildRuntime.Contract ?? CastleGuildRuntime.Quest.LastReportedId,
       HuntRuntime.Settings(d).Enabled, enabled && normal))).ToArray();
   var rule = HuntGuildRuntime.Config.Rewards.FirstOrDefault(x => x.HuntId == definition.Id && x.Enabled);
   var item = HuntGuildRuntime.Config.EnableVictoryItems && rule != null ?
       HuntGuildRuntime.Items.FirstOrDefault(x => x.Id == rule.RewardId) : null;
   string? itemLabel = item?.Name;
   if(item is {Kind:0,UseCount:>1})itemLabel += $" ({item.UseCount} uses)";
   string bonus = HuntCatalogueRules.Bonus(definition, setting, HuntRuntime.Config).ToString("N0");
   string rewardCondition = item == null ? "" : " Only if native loot is empty and your bag has room.";
   string reason = !normal ? "Available on Normal difficulty." : !enabled ? "Hunt requests are disabled." :
       !setting.Enabled ? (definition.WalkingVariants.Length>0 ? "Disabled in Guild settings." : card.Evidence) :
       state == GuildQuestState.AwaitingReport ? "Report the completed hunt under Guild Status." :
       state == GuildQuestState.Accepted ? "Finish or withdraw your active contract first." :
       definition.WalkingVariants.Length>0 ? card.Evidence+rewardCondition :
       item == null ? "Original battle loot and purse limits apply." : "Only if native loot is empty and your bag has room.";
   string confirm = normal && enabled && setting.Enabled && state is not (GuildQuestState.Accepted or GuildQuestState.AwaitingReport)
       ? "Accept" : "Unavailable";
   if(developer&&confirm!="Unavailable")confirm="Select";
   string readinessLine = "";
   if (!preview)
   {
    int[] party = StarBondRuntime.FieldParty();
    int activeBonds = StarBondRules.Catalogue.Count(b => StarBondRules.Includes(b, party));
    readinessLine = "\n" + GuildPresentation.ReadinessStrip(StarBondRuntime.PartyAverageLevel(), activeBonds, ArmyProgressionRuntime.Current.MoraleBonusCharges);
   }
   return GuildRebornScreen.Paginate(new("HUNT CONTRACTS", rows, focus, card.Name, $"{card.Destination}  ·  {card.Danger}",
       $"{card.Monsters}\n{card.Tactics}", $"Battle Potch + {bonus} bonus" +
           (itemLabel == null ? "" : $"\nPossible item  {itemLabel}"), reason + readinessLine, status, confirm, back, preview));
  }

  if (page == GuildPage.ArmyRoster)
  {
   var roster = ArmyProgressionRuntime.RosterSnapshot();
   if (roster.Length == 0)
   {
    return new("COMMANDER ROSTER", new[] { new GuildMenuRow("No veterans yet", ArmyProgressionRuntime.Enabled ? "Complete a drill" : "Disabled in settings") }, 0,
        "Army Progression", ArmyProgressionRuntime.Enabled ? "Ready" : "Progression disabled",
        "Allied commanders earn persistent XP from qualifying Army Training victories and Hall Nightmare clears.",
        "Ranks: Recruit -> Lieutenant (100) -> Captain (250) -> General (500) -> Marshal (900).",
        "Save normally to retain earned progress; loading an earlier save restores its corresponding army.",
        status, "Back", back, preview);
   }
   focus = Math.Clamp(focus, 0, roster.Length - 1);
   var rows = roster.Select(c =>
   {
    var rank = ArmyProgressionRules.RankForXp(c.Xp);
    return new GuildMenuRow(c.Name, $"{ArmyProgressionRules.RankTitle(rank)} · {c.Xp} XP · {ArmyProgressionRules.DoctrineTitle(c.Doctrine)}");
   }).ToArray();
   var sel = roster[focus];
   var selRank = ArmyProgressionRules.RankForXp(sel.Xp);
   int nextXp = ArmyProgressionRules.NextRankXp(selRank);
   int floorXp = ArmyProgressionRules.RankThresholds[(int)selRank];
   float progressFrac = selRank == ArmyRank.Marshal ? 1f : Math.Clamp((float)(sel.Xp - floorXp) / Math.Max(1, nextXp - floorXp), 0f, 1f);
   return GuildRebornScreen.Paginate(new("COMMANDER ROSTER", rows, focus, sel.Name,
       ArmyProgressionRules.PromotionSummary(sel),
       $"Active rank: {ArmyProgressionRules.RankBenefits(selRank)}\nDoctrine: {ArmyProgressionRules.DoctrineTitle(sel.Doctrine)} · {ArmyProgressionRules.DoctrineDescription(sel.Doctrine)}",
       $"Drills won: {sel.DrillsWon}   Story wars: {sel.StoryWarsWon}   Nightmare clears: {sel.NightmareClears}",
       "Confirm cycles Doctrine (None / Vanguard / Bulwark / Tactician). Save at an inn or orb to bind progress.",
       status, "Cycle Doctrine", back, preview, GuildMenuNavigation.Breadcrumb(page), progressFrac));
  }

  if(page==GuildPage.TreasureRegions)
  {
   var profiles=preview?TreasureRuntime.Catalogue.Profiles:TreasureRuntime.KnownProfiles();
   string Habitat(TreasureProfile p)=>TreasureRuntime.Catalogue.Regions.Single(r=>r.TableId==p.TableId).Name;
   var groups=profiles.GroupBy(Habitat).OrderBy(g=>g.Key,StringComparer.Ordinal).ToArray();
   if(groups.Length==0)return new("HUNTING GROUNDS",new[]{new GuildMenuRow("No habitats recorded","Win an ordinary walking battle")},0,"Hunter's Atlas","Regional treasure discoveries",
       "Ordinary victories record the monsters in each habitat. Unknown treasure names remain concealed until an owned native reward is actually received.","Four rarity bands · native loot keeps priority","No travel or story access is unlocked by this atlas.",status,"Browse",back,preview);
   focus=Math.Clamp(focus,0,groups.Length-1);var chosen=groups[focus];
   int total=chosen.Sum(p=>p.Rewards.SelectMany(a=>a).Distinct().Count());
   int known=chosen.Sum(p=>p.Rewards.SelectMany(a=>a).Distinct().Count(id=>ArmyProgressionRuntime.TreasureSnapshot(p.Key).Obtained.Contains(id)));
   var rows=groups.Select(g=>new GuildMenuRow(g.Key,$"{g.Count()} monster records")).ToArray();
   return GuildRebornScreen.Paginate(new("HUNTING GROUNDS",rows,focus,chosen.Key,"Hunter's Atlas · regional journal",
       $"{chosen.Count()} encountered monster records in this habitat. Browse their known combat hints, defeat counts and treasure discoveries.",
       $"Treasures discovered: {known}/{total}","Confirm to browse this region. Unobtained items remain ???; story access still controls travel.",status,"Browse monsters",back,preview));
  }

  if(page==GuildPage.TreasureJournal)
  {
   var profiles=preview?TreasureRuntime.Catalogue.Profiles.Take(6).ToArray():TreasureRuntime.KnownProfiles()
       .Where(p=>CastleGuildRuntime.Menu.TreasureRegion.Length==0||TreasureRuntime.Catalogue.Regions.Single(r=>r.TableId==p.TableId).Name==CastleGuildRuntime.Menu.TreasureRegion).ToArray();
   if(profiles.Length==0)return new("TREASURE BESTIARY",new[]{new GuildMenuRow("No regional records yet","Win ordinary walking battles")},0,"Hunter's Treasure Journal","Discover treasures through exploration",
       !TreasureRuntime.Enabled?"Reforged Treasures is disabled. Select the Homecoming profile or enable the module and its Regional Treasure Tables option.":!TreasureRuntime.DiscoveryEnabled?"Treasure discovery tracking is disabled. Enable Bestiary Treasure Discovery to record habitats and obtained items.":"Defeat ordinary monsters to record their habitats and possible treasures. Item identities remain ??? until you actually receive them.",
       "Common · Uncommon · Rare · Exceptional","Native drops take priority. Save normally to retain discoveries.",status,"Browse",back,preview);
   focus=Math.Clamp(focus,0,profiles.Length-1);var profile=profiles[focus];
   var entry=ArmyProgressionRuntime.TreasureSnapshot(profile.Key);
   if(preview){entry=new(){Defeated=17,Obtained=new(profile.Rewards[0],StringComparer.Ordinal)};}
   string Habitat(TreasureProfile p)=>TreasureRuntime.Catalogue.Regions.Single(r=>r.TableId==p.TableId).Name;
   int total=profile.Rewards.SelectMany(p=>p).Distinct().Count();int known=profile.Rewards.SelectMany(p=>p).Distinct().Count(id=>entry.Obtained.Contains(id));
   var rows=profiles.Select(p=>new GuildMenuRow(p.Name,Habitat(p))).ToArray();
   string weak=ArmyProgressionRuntime.Current.Bestiary?.GetValueOrDefault(profile.MonsterId)?.WeaknessHint??"Prepare for the region's native enemies";
   return GuildRebornScreen.Paginate(new("TREASURE BESTIARY",rows,focus,profile.Name,$"{Habitat(profile)} · Defeated: {entry.Defeated}",
       string.Join("\n",TreasureRules.DiscoveryLines(TreasureRuntime.Catalogue,profile,entry.Obtained)),
       $"Treasures discovered: {known}/{total} · {profile.Theme}",
       $"{weak}. One weighted offer after eligible wins with no native drop; inventory acceptance required.",status,"Browse",back,preview));
  }
  if(page is GuildPage.Quartermaster or GuildPage.CastleDevelopment or GuildPage.PurchaseConfirm)
  {
   var upgrades=Reforged2Rules.CastleUpgrades;var stock=Reforged2Rules.QuartermasterStock;
   bool confirming=page==GuildPage.PurchaseConfirm;
   int index=confirming?(preview?upgrades.Length:CastleGuildRuntime.Menu.PurchaseIndex):page==GuildPage.CastleDevelopment?focus:upgrades.Length+focus;
   index=Math.Clamp(index,0,upgrades.Length+stock.Length-1);
   int balance=ArmyProgressionRuntime.Current.Commendations;
   bool upgrade=index<upgrades.Length;
   string name=upgrade?upgrades[index].Name:stock[index-upgrades.Length].Name;
   string desc=upgrade?upgrades[index].Description:stock[index-upgrades.Length].Description;
   int cost=upgrade?upgrades[index].CostCommendations:stock[index-upgrades.Length].CostCommendations;
   bool owned=upgrade&&ArmyProgressionRuntime.HasUpgrade(upgrades[index].Id);
   int occupied=preview?18:Framework.Singleton<GAME_WORK>.instance?.party_data?.party_item?.Count(i=>i!=null&&i.item_no!=0)??0;
   int quantity=0;
   if(!upgrade&&!preview&&HuntGuildRuntime.Items.FirstOrDefault(a=>a.Id==stock[index-upgrades.Length].ItemId) is {} itemAudit&&Framework.Singleton<GAME_WORK>.instance?.party_data?.party_item is {} inventory)
    quantity=inventory.Count(i=>i!=null&&i.item_no==itemAudit.Number&&((i.use_cnt>>4)&7)==itemAudit.Kind);
   string capacity=upgrade?"Permanent castle benefit; already-built upgrades cannot be purchased twice.":$"In party bag: {quantity} stack(s) · {occupied}/30 slots occupied. Native item validation and capacity rules apply.";
   var rows=confirming?new[]{new GuildMenuRow("Keep browsing","No currency spent"),new GuildMenuRow("Confirm exchange",$"{cost} Commendation(s)")}:
       page==GuildPage.CastleDevelopment?upgrades.Select(u=>new GuildMenuRow(u.Name,ArmyProgressionRuntime.HasUpgrade(u.Id)?"Built · Active":$"{u.CostCommendations} Commendations")).ToArray():
       stock.Select(o=>new GuildMenuRow(o.Name,$"{o.CostCommendations} Comm. · {o.Category}")).ToArray();
   focus=Math.Clamp(focus,0,rows.Length-1);
   string section=confirming?"CONFIRM EXCHANGE":upgrade?"CASTLE DEVELOPMENT":"QUARTERMASTER";
   string outcome=owned?"Already built · active":balance<cost?$"Need {cost-balance} more Commendation(s)":!upgrade&&occupied>=30?"Bag full · make room before exchange":"Available";
   return GuildRebornScreen.Paginate(new(section,rows,focus,name,$"Balance: {balance} Dunan Commendations · {outcome}",
       desc,$"Cost: {cost} Commendation(s)"+(confirming?" · Confirm again to spend":""),capacity+" Save normally to retain the transaction.",
       status,confirming?(focus==0?"Keep browsing":"Confirm exchange"):"Review exchange",back,preview));
  }

  if (page == GuildPage.PartyTalents)
  {
   var list = ArmyProgressionRuntime.PartyMasterySnapshot();
   if (list.Length == 0)
   {
    return new("PARTY TALENTS", new[] { new GuildMenuRow("No heroes tracked yet", "Win a battle") }, 0,
        "Party Talents", "Mastery Rank I–V",
        "Every party member earns Mastery XP from battles and can specialize as a Berserker, Arcanist, Bulwark, or Tactician.",
        "Rank III (250 XP) upgrades every Talent's power tier!",
        "Stored permanently in your save-bound ledger. Native saves stay vanilla.",
        status, "Back", back, preview);
   }
   focus = Math.Clamp(focus, 0, list.Length - 1);
   var rows = list.Select(m => new GuildMenuRow(m.Name, $"Rank {Reforged5Rules.MasteryRankForXp(m.Xp)} · {Reforged5Rules.TalentTitle(m.Talent)}")).ToArray();
   var sel = list[focus];
   int rank = Reforged5Rules.MasteryRankForXp(sel.Xp);
   int floorXp = Reforged5Rules.MasteryThresholds[rank - 1];
   int nextXp = rank >= 5 ? Reforged5Rules.MasteryThresholds[4] : Reforged5Rules.MasteryThresholds[rank];
   float pFrac = rank >= 5 ? 1f : Math.Clamp((float)(sel.Xp - floorXp) / Math.Max(1, nextXp - floorXp), 0f, 1f);
   return GuildRebornScreen.Paginate(new("PARTY TALENTS", rows, focus, sel.Name,
       $"Mastery Rank {rank}  ·  {sel.Xp} XP  ·  {Reforged5Rules.TalentTitle(sel.Talent)}",
       Reforged5Rules.TalentDescription(sel.Talent),
       rank >= 3 ? "Rank III+ Mastery Bonus ACTIVE!" : $"Reach 250 XP (Rank III) to empower {Reforged5Rules.TalentTitle(sel.Talent)}.",
       "Confirm cycles Talent: Unassigned -> Berserker -> Arcanist -> Bulwark -> Tactician.",
       status, "Cycle Talent", back, preview, GuildMenuNavigation.Breadcrumb(page), pFrac));
  }

  if (page == GuildPage.WarSquads)
  {
   var roster = ArmyProgressionRuntime.RosterSnapshot();
   if (roster.Length == 0)
   {
    return new("WAR SQUADS", new[] { new GuildMenuRow("No commanders enlisted", "Win a drill first") }, 0,
        "War Squads", "Training branches and officer synergies",
        "Customize any enlisted commander's unit branch (Infantry / Archer / Magicians) on disposable clones.",
        "War Synergy Pairs: Flik+Viktor · Shu+Apple · Luc+Mazus · Humphrey+Georg",
        "Complete a qualifying Army Training drill to enlist commanders.",
        status, "Back", back, preview);
   }
   focus = Math.Clamp(focus, 0, roster.Length - 1);
   var rows = roster.Select(c => new GuildMenuRow(c.Name, Reforged5Rules.BranchOverrideTitle(c.BranchOverride))).ToArray();
   var sel = roster[focus];
   var syn = ArmyProgressionRules.WarSynergies.FirstOrDefault(s => s.FirstNameId == sel.NameId || s.SecondNameId == sel.NameId);
   string synLine = syn != null ? $"War Synergy Pair: {syn.Title} (+{syn.AtkBonus} ATK, +{syn.DefBonus} DEF when grouped together)" : "No named War Synergy pair for this commander.";
   return GuildRebornScreen.Paginate(new("WAR SQUADS", rows, focus, sel.Name,
       $"{Reforged5Rules.BranchOverrideTitle(sel.BranchOverride)}  ·  {ArmyProgressionRules.DoctrineTitle(sel.Doctrine)}",
       synLine,
       "Branch overrides reshape your squad's tactical role during Custom Skirmishes without touching native story data.",
       "Confirm cycles Branch: Default -> Infantry -> Archer -> Magicians.",
       status, "Cycle Branch", back, preview, GuildMenuNavigation.Breadcrumb(page)));
  }

  if (page == GuildPage.TowerOfDunan)
  {
   var led = ArmyProgressionRuntime.Current;
   if (TowerOfDunanRuntime.PendingRelicDraft)
   {
    var choices = TowerOfDunanRuntime.DraftChoices;
    focus = Math.Clamp(focus, 0, choices.Length - 1);
    var rows = choices.Select(r => new GuildMenuRow(r.Name, Reforged5Rules.IsWardenFloor(TowerOfDunanRuntime.FloorsCleared) ? "★ LEGENDARY Relic" : "Roguelite Relic")).ToArray();
    var sel = choices[focus];
    return new("TOWER RELIC DRAFT", rows, focus, sel.Name,
        $"Floor {TowerOfDunanRuntime.FloorsCleared} Cleared  ·  Active Relics: {TowerOfDunanRuntime.ActiveRelics.Count}",
        sel.Summary,
        $"Next Floor: Floor {TowerOfDunanRuntime.FloorsCleared + 1} (HP x{Reforged5Rules.TowerFloorHpMultiplier(TowerOfDunanRuntime.FloorsCleared + 1):0.00})",
        "Choose 1 of 3 Relics for this Tower run. Floor 5/10/15 Warden clears grant Legendary Relics!",
        status, "Draft Relic", back, preview);
   }
   bool active = TowerOfDunanRuntime.RunActive;
   int nextFloor = active ? TowerOfDunanRuntime.FloorsCleared + 1 : 1;
   int cashPotch = Reforged5Rules.TowerCashOutPotch(TowerOfDunanRuntime.FloorsCleared, TowerOfDunanRuntime.HasOwnedRelic("golden-chalice"), TowerOfDunanRuntime.BloodOathActive);
   int cashComm = Reforged5Rules.TowerCashOutCommendations(TowerOfDunanRuntime.FloorsCleared, TowerOfDunanRuntime.HasOwnedRelic("golden-chalice"), TowerOfDunanRuntime.BloodOathActive);
   var tRows = active
       ? new[]
       {
        new GuildMenuRow($"Ascend to Floor {nextFloor}", $"HP x{Reforged5Rules.TowerFloorHpMultiplier(nextFloor):0.00} · DMG x{Reforged5Rules.TowerFloorDamageMultiplier(nextFloor):0.00}"),
        new GuildMenuRow("Cash Out & Claim Spoils", $"{cashPotch:N0} Potch · +{cashComm} Comm.")
       }
       : new[]
       {
        new GuildMenuRow("Begin Tower Ascent", $"Floor 1 · Record: Floor {led.HighestTowerFloor}"),
        new GuildMenuRow("Tower Pact: " + (TowerOfDunanRuntime.BloodOathActive ? "Blood Oath ON" : "Standard"), TowerOfDunanRuntime.BloodOathActive ? "+15% Enemy DMG · 1.5x Potch & +2 Comm." : "Confirm to toggle Blood Oath")
       };
   focus = Math.Clamp(focus, 0, tRows.Length - 1);
   var allRelics = Reforged5Rules.TowerRelics.Concat(Reforged5Rules.LegendaryRelics);
   string relicsText = TowerOfDunanRuntime.ActiveRelics.Count > 0
       ? "Active Relics: " + string.Join(", ", allRelics.Where(r => TowerOfDunanRuntime.ActiveRelics.Contains(r.Id)).Select(r => r.Name))
       : "No Relics drafted yet. Clear floors to draft Relics; every 5th floor is a Warden Boss dropping a Legendary Relic!";
   return new("TOWER OF DUNAN", tRows, focus,
       active && focus == 1 ? "Cash Out Tower Run" : !active && focus == 1 ? "Tower Risk Pact (Blood Oath)" : $"Tower of Dunan · Floor {nextFloor}",
       $"Highest Floor Record: {led.HighestTowerFloor}  ·  Pact: {(TowerOfDunanRuntime.BloodOathActive ? "Blood Oath" : "Standard")}",
       relicsText,
       active ? $"Current Spoils: {cashPotch:N0} Potch · +{cashComm} Commendation(s)"
              : "Endless Roguelite Gauntlet · 12 Relics + 3 Legendary Warden Relics.",
       "Requires Hall of Echoes enabled. Losing a floor ends the run with no Cash-Out!",
       status, active && focus == 1 ? "Cash Out" : !active && focus == 1 ? "Toggle Pact" : "Ascend", back, preview);
  }

  if (page == GuildPage.Codex)
  {
   var ledger = ArmyProgressionRuntime.Current;
   var hRank = Reforged2Rules.HunterRankForClears(ledger.HuntsCompleted);
   var bounty = Reforged2Rules.ActiveBounty(ledger.ActiveBountyIndex);
   int[] party = preview ? new[]{7,8,30,26,33,32} : StarBondRuntime.FieldParty();
   int activeBonds = StarBondRules.Catalogue.Count(b => StarBondRules.Includes(b, party));
   var codexRows = new[]
   {
    new GuildMenuRow("Army Campaign", $"{ledger.TotalDrillsWon} drills · {ledger.Commendations} Commendations"),
    new GuildMenuRow("Allied Stance", Reforged2Rules.StanceTitle(ArmyProgressionRuntime.ActiveStance)),
    new GuildMenuRow("Hunt Guild", $"{Reforged2Rules.HunterRankTitle(hRank)} · {ArmyProgressionRules.HuntModifierTitle(ArmyProgressionRuntime.ActiveHuntModifier)}"),
    new GuildMenuRow("Hunter's Bestiary", $"Treasure journal · {activeBonds} active Star Bonds"),
    new GuildMenuRow("War Mutator", Reforged2Rules.MutatorTitle(ArmyProgressionRuntime.ActiveMutator)),
    new GuildMenuRow("Dunan Honors", $"{ledger.UnlockedHonors?.Count ?? 0} / {Reforged2Rules.Honors.Length} unlocked"),
    new GuildMenuRow("Party Talents", $"{ledger.PartyMastery?.Count ?? 0} heroes · Build Trees"),
    new GuildMenuRow("Tower of Dunan", TowerOfDunanRuntime.PendingRelicDraft ? "★ Relic Draft Ready!" : TowerOfDunanRuntime.RunActive ? $"Floor {TowerOfDunanRuntime.FloorsCleared} Active" : $"Endless · Best Fl.{ledger.HighestTowerFloor}"),
    new GuildMenuRow("War Squads", $"{ledger.Commanders.Count} commanders · Branches")
   };
   focus = Math.Clamp(focus, 0, codexRows.Length - 1);
   var (cTitle, cArea, cDesc, cReward, cCond) = focus switch
   {
    0 => ("Army Campaign Record", $"Drills: {ledger.TotalDrillsWon} ({ledger.TotalVeteranDrillsWon} Veteran) · Commendations: {ledger.Commendations}",
          $"Tracked commanders: {ledger.Commanders.Count}. Castle Upgrades: {ledger.CastleUpgrades?.Count ?? 0}/{Reforged2Rules.CastleUpgrades.Length}.\nActive Bounty: {bounty.Title} ({ledger.ActiveBountyProgress}/{bounty.Target})."
          + (ledger.ActiveNemesis != null ? $"\n☠ Nemesis: {ledger.ActiveNemesis.Name} {ledger.ActiveNemesis.Title} (Tier {ledger.ActiveNemesis.Tier})" : ""),
          ArmyProgressionRuntime.Enabled ? "Army Progression ON · Spend Commendations at Quartermaster" : "Army Progression OFF (EnableArmyProgression)",
          "Progress binds automatically to your save fingerprint whenever you save."),
    1 => ($"Allied War Stance · {Reforged2Rules.StanceTitle(ArmyProgressionRuntime.ActiveStance)}", $"Morale Charges: {ledger.MoraleBonusCharges}  ·  Hall Nightmare: {ledger.HallNightmareClears}",
          Reforged2Rules.StanceDescription(ArmyProgressionRuntime.ActiveStance) + "\nVeteran drills arm +1 morale rune charge; Hall Nightmare clears grant +35 War XP.",
          "Confirm cycles Stance (Balanced / All-Out Assault / Iron Phalanx / Swift March).",
          "Applied cleanly to allied war units on disposable clones."),
    2 => ($"Hunt Guild · {Reforged2Rules.HunterRankTitle(hRank)}", $"Cleared: {ledger.HuntsCompleted}  ·  Potch Bonus: x{Reforged2Rules.HunterPotchBonusMultiplier(hRank):0.00}",
          ArmyProgressionRules.HuntModifierDescription(ArmyProgressionRuntime.ActiveHuntModifier) + "\n" + CastleGuildRuntime.QuestSummary,
          ArmyProgressionRuntime.HuntModifiersEnabled ? "Confirm cycles Hunt Risk Modifier (+35% bonus Potch)." : "Enable EnableHuntModifiers in settings to toggle Hunt modifiers.",
          "Reporting completed hunts grants +1 Dunan Commendation and advances Hunter Rank."),
    3 => ("Star Bonds & Hunter's Bestiary", $"{activeBonds}/{StarBondRules.Catalogue.Length} Bonds · {ledger.Bestiary?.Count ?? 0} Species Catalogued",
          "Press F5 anytime to inspect your Hunter's Bestiary. Every 10 unique species catalogued pays +1 Dunan Commendation.",
          $"Bounties Completed: {ledger.BountiesCompleted}   ·   Nemeses Slain: {ledger.NemesesSlain}",
          "Confirm opens the regional Treasure Bestiary; F5 retains the compact field reference."),
    4 => ($"War Mutator · {Reforged2Rules.MutatorTitle(ArmyProgressionRuntime.ActiveMutator)}", "Applies to Army Training & Custom Skirmishes",
          Reforged2Rules.MutatorDescription(ArmyProgressionRuntime.ActiveMutator),
          ArmyProgressionRuntime.ActiveMutator != WarMutator.Standard ? "+1 Bonus Dunan Commendation on Drill/Skirmish Victory!" : "No extra bonus under Standard Battlefield.",
          "Confirm cycles Mutator (Standard / Blood Moon / Iron Attrition)."),
    5 => ("Dunan Honors & Achievements", $"{ledger.UnlockedHonors?.Count ?? 0} of {Reforged2Rules.Honors.Length} Honors Unlocked (+2 Comm. each)",
          string.Join(" · ", Reforged2Rules.Honors.Select(h => (ledger.UnlockedHonors?.Contains(h.Id) == true ? "★ " : "○ ") + h.Title)),
          $"Apex Packs Cleared: {ledger.ApexPacksCleared}  ·  Bounties: {ledger.BountiesCompleted}  ·  Drills: {ledger.TotalDrillsWon}",
          "Each Honor unlocks automatically in-game and awards +2 Dunan Commendations."),
    6 => ("Party Character Talents (108 Stars)", $"{ledger.PartyMastery?.Count ?? 0} Heroes Tracked",
          "Assign Berserker, Arcanist, Bulwark, or Tactician builds to any of the 108 Stars. Rank III (250 XP) empowers every Talent!",
          "Makes every favorite Suikoden II character viable for Nightmare endgame.",
          "Confirm opens the Party Talents builder."),
    7 => ("Tower of Dunan · Endless Roguelite", $"Highest Floor: {ledger.HighestTowerFloor}  ·  Active Relics: {TowerOfDunanRuntime.ActiveRelics.Count}",
          "Battle through escalating floors, draft 1 of 3 Relics after every floor (Legendary Relics on Floor 5/10/15!), and Cash Out for Potch & Commendations!",
          "12 Relics + 3 Legendary Warden Relics + optional Blood Oath Risk Pact.",
          "Confirm opens the Tower of Dunan."),
    _ => ("War Squad Branch Builder", $"{ledger.Commanders.Count} Enlisted Commanders",
          "Reassign any enlisted commander's unit branch (Infantry / Archer / Magicians) for Custom Skirmishes and inspect War Synergy pairs.",
          "Synergy Pairs: Flik+Viktor · Shu+Apple · Luc+Mazus · Humphrey+Georg.",
          "Confirm opens the War Squads customizer.")
   };
   return GuildRebornScreen.Paginate(new("TACTICIAN'S CODEX", codexRows, focus, cTitle, cArea, cDesc, cReward, cCond, status,
       focus == 1 ? "Cycle Stance" : focus == 2 && ArmyProgressionRuntime.HuntModifiersEnabled ? "Cycle Modifier" : focus == 4 ? "Cycle Mutator" : focus == 5 ? "Export Chronicle" : focus is 6 or 7 or 8 ? "Open" : "Back", back, preview));
  }

  if (page == GuildPage.Training && focus >= GuildMenuNavigation.TrainingDrillCount)
  {
   var trainingAllRows = Drills.Select((row, i) =>
       new GuildMenuRow(row.Title, preview || TrainingWar.Unavailable((TrainingWar.Drill)i).Length == 0 ? row.Note : "Unavailable"))
       .Concat(new[]
       {
        new GuildMenuRow("Commander Roster", ArmyProgressionRuntime.Enabled ? $"{ArmyProgressionRuntime.Current.Commanders.Count} tracked" : "Progression OFF"),
        new GuildMenuRow("Drill Directive", ArmyProgressionRuntime.DirectivesEnabled ? ArmyProgressionRules.DirectiveTitle(ArmyProgressionRuntime.ActiveDirective) : "Directives OFF"),
        new GuildMenuRow("Quartermaster Shop", $"{ArmyProgressionRuntime.Current.Commendations} Commendation(s)"),
        new GuildMenuRow("Tactician's Codex", "Ranks, Hunter & Synergy")
       }).ToArray();
   var (mTitle, mArea, mDesc, mReward, mCond, mConfirm) = focus switch
   {
    GuildMenuNavigation.RosterRow => ("Commander Roster & Doctrines", ArmyProgressionRuntime.Enabled ? "Army Progression ON" : "Optional opt-in",
        "Inspect persistent commander ranks, XP, and assign Vanguard, Bulwark, or Tactician doctrines.",
        "Ranks unlock stat bonuses and safe native SP_* abilities.",
        "Bound to save fingerprints in army-ledger.json; native saves stay vanilla.", "Open Roster"),
    GuildMenuNavigation.DirectiveRow => ("Drill Directive: " + ArmyProgressionRules.DirectiveTitle(ArmyProgressionRuntime.ActiveDirective),
        ArmyProgressionRuntime.DirectivesEnabled ? "Active for next drill" : "EnableDrillDirectives = false",
        ArmyProgressionRules.DirectiveDescription(ArmyProgressionRuntime.ActiveDirective),
        $"XP x{ArmyProgressionRules.DirectiveXpMultiplier(ArmyProgressionRuntime.ActiveDirective):0.00}   ·   Potch x{ArmyProgressionRules.DirectivePotchMultiplier(ArmyProgressionRuntime.ActiveDirective):0.00}",
        "Confirm cycles: Standard -> Iron Wall -> No Field Medicine -> Forced March.",
        ArmyProgressionRuntime.DirectivesEnabled ? "Cycle Directive" : "Disabled"),
    GuildMenuNavigation.QuartermasterRow => ("Castle Quartermaster", $"Balance: {ArmyProgressionRuntime.Current.Commendations} Dunan Commendation(s)",
        "Exchange Dunan Commendations earned from Hunts, Custom Skirmishes, and Hall Medals for rare Runes, Growth Stones, and supplies.",
        "10 audited native items delivered straight to your bag.",
        "Requires an open bag slot. Save at an inn or orb to persist your Commendation ledger.", "Open Shop"),
    _ => ("Tactician's Codex", "Dunan War & Guild Overview",
        "View Army Progression records, Hunter Rank, Cross-Theater Synergy morale charges, and active Star Bonds.",
        "Confirm on Hunt Guild row to cycle Hunt Risk Modifiers.", "Save normally to retain earned progress.", "Open Codex")
   };
   return GuildRebornScreen.Paginate(new("ARMY TRAINING", trainingAllRows, focus, mTitle, mArea, mDesc, mReward, mCond, status, mConfirm, back, preview));
  }

  int browseMode=preview?(drillIndex>=6?2:1):CastleGuildRuntime.Menu.TrainingBrowseMode;
  var drill = (TrainingWar.Drill)(page == GuildPage.Difficulty ? drillIndex : browseMode==2?focus+6:focus);
  string unavailable = preview ? "" : TrainingWar.Unavailable(drill);
  bool veteranAllowed = preview || TrainingWar.VeteranAvailable(drill);
  bool veteran = page == GuildPage.Difficulty && focus == 1;
  string description = drill switch
  {
   TrainingWar.Drill.FortDefense => "Protect the fort with four squads. Rout the opposing commander before the breach.",
   TrainingWar.Drill.CommanderRout => "Command the allied squads and fight beyond turn three until one army is routed.",
   TrainingWar.Drill.War3 => "Fight on the original War 3 battlefield. The story timer can end the drill.",
   TrainingWar.Drill.War6 => "Clash against Kiba's vanguard on the audited War 6 battlefield under full training save protection.",
   TrainingWar.Drill.War13 => "Hold the line on the audited War 13 Rockaxe Front against coordinated Highland forces.",
   TrainingWar.Drill.SkirmishCrimson => Reforged2Rules.Skirmishes[0].Description,
   TrainingWar.Drill.SkirmishIronSiege => Reforged2Rules.Skirmishes[1].Description,
   TrainingWar.Drill.SkirmishGrandArmy => Reforged2Rules.Skirmishes[2].Description,
   TrainingWar.Drill.SkirmishBlitz => Reforged2Rules.Skirmishes[3].Description,
   TrainingWar.Drill.SkirmishNightmare => Reforged2Rules.Skirmishes[4].Description,
   TrainingWar.Drill.SkirmishIronVanguard => Reforged2Rules.Skirmishes[5].Description,
   TrainingWar.Drill.SkirmishBastion => Reforged2Rules.Skirmishes[6].Description,
   TrainingWar.Drill.SkirmishImperialApex => Reforged2Rules.Skirmishes[7].Description,
   TrainingWar.Drill.SkirmishTwinBlades => Reforged2Rules.Skirmishes[8].Description,
   TrainingWar.Drill.SkirmishDunanFinale => Reforged2Rules.Skirmishes[9].Description,
   _ => "Practice on the original War 1 battlefield. The story timer can end the drill."
  };
  var allDrillRows=Drills;
  var trainingRows=page==GuildPage.Training
      ?(browseMode==2?allDrillRows.Skip(6).Take(10):browseMode==1?allDrillRows.Take(4):allDrillRows.Concat(new[]{
          new GuildMenuRow("Commander Roster","Officers and doctrines"),new GuildMenuRow("Drill Directive","Optional rules"),new GuildMenuRow("Quartermaster","Supplies"),new GuildMenuRow("Archives","Campaign records")}))
       .Select((row,i)=>new GuildMenuRow(row.Title,preview||TrainingWar.Unavailable((TrainingWar.Drill)(browseMode==2?i+6:i)).Length==0?row.Note:"Story or settings requirement")).ToArray()
      :new[]{new GuildMenuRow("Standard","Current scenario rules"),new GuildMenuRow("Veteran",veteranAllowed?"Coordinated enemy tactics":"Unavailable")};
  string directiveNote = ArmyProgressionRuntime.DirectivesEnabled && ArmyProgressionRuntime.ActiveDirective != DrillDirective.None
      ? $"  ·  Directive: {ArmyProgressionRules.DirectiveTitle(ArmyProgressionRuntime.ActiveDirective)}" : "";
  var skSpec = (int)drill >= 6 && (int)drill - 6 < Reforged2Rules.Skirmishes.Length ? Reforged2Rules.Skirmishes[(int)drill - 6] : null;
  int projectedComm = (skSpec != null ? skSpec.Commendations : (veteran ? 2 : 1))
      + (ArmyProgressionRuntime.ActiveMutator != WarMutator.Standard ? 1 : 0);
  int basePotch = SkirmishRules.BaseReward(skSpec,veteran);
  string briefing = page == GuildPage.Difficulty
      ? $"\nLoadout: {Reforged2Rules.StanceTitle(ArmyProgressionRuntime.ActiveStance)} · {Reforged2Rules.MutatorTitle(ArmyProgressionRuntime.ActiveMutator)}{directiveNote}"
      : "";
  string reward = Plugin.Options.EnableTrainingRewards.Value ?
      (page == GuildPage.Training && veteranAllowed ?
          $"Base Potch  {basePotch:N0} Standard  /  {SkirmishRules.BaseReward(skSpec,true):N0} Veteran\n+{projectedComm}{(skSpec==null?$" / +{projectedComm+1}":"")} Commendations{directiveNote}" :
          $"{basePotch:N0} base Potch  ·  +{projectedComm} Commendation(s){directiveNote}") : $"Potch disabled · +{projectedComm} Commendation(s)";
  string condition = unavailable.Length != 0 ? unavailable : veteran && !veteranAllowed ?
      "Veteran requires the native tactics options and a verified battlefield." :
      (skSpec!=null?SkirmishRules.Readiness(skSpec)+". Protect your commander. Defeat can mean Game Over. No spoils for withdrawal or defeat.":"Rewards require routing the opposing commander. Timed endings and defeat pay no Potch.") + briefing;
  return GuildRebornScreen.Paginate(new(page == GuildPage.Training ? "ARMY TRAINING" : "CHOOSE DIFFICULTY", trainingRows, focus,
      Drills[(int)drill].Title, Drills[(int)drill].Note,
      description, reward, condition, status,
      unavailable.Length != 0 || veteran && !veteranAllowed ? "Unavailable" :
          page == GuildPage.Training ? "Choose difficulty" : "Start drill", back, preview));
 }

 [Il2CppInterop.Runtime.Attributes.HideFromIl2Cpp]
 void Label(GuildDrawText text,float x,float y,float scale)
 {
  var rect=ToRect(text.Box,x,y,scale);
  var content=new GUIContent(text.Text);
  int size=Math.Max(12,(int)Math.Round(text.Size*scale));
  var style=Style(size);
  style.wordWrap=true;
  int min=Math.Max(11,(int)(14*scale));
  while(size>min&&style.CalcHeight(content,rect.width)>rect.height)
  {
   style=Style(--size);
   style.wordWrap=true;
  }
  style.normal.textColor=new Color(.015f,.03f,.09f,.88f);
  GUI.Label(new Rect(rect.x+1.5f,rect.y+1.5f,rect.width,rect.height),content,style);
  style.normal.textColor=Tone(text.Tone);
  GUI.Label(rect,content,style);
 }

 public void OnGUI()
 {
  bool previewSmoke=HuntGuildRuntime.RenderSmoke;
  if(previewSmoke){smokeGuiCalls++;if(Event.current?.type==EventType.Layout)smokeLayouts++;if(Event.current?.type==EventType.Repaint)smokeRepaints++;}
  if(previewSmoke&&(nextCaptureAt<0||smokeScreen>=SmokeScreens.Length||Event.current?.type!=EventType.Repaint))return;
  var offer=previewSmoke&&SmokeScreens[smokeScreen].FieldOffer
      ? HuntRuntime.BrowseOrder.FirstOrDefault() :fieldOffer;
  bool dialogue=!previewSmoke&&CastleGuildRuntime.Dialogue.Active;
  bool roomPrompt=!previewSmoke&&!dialogue&&!HuntGuildRuntime.Visible&&CastleRoomNpcRuntime.PromptVisible;
  bool dungeonPrompt=!previewSmoke&&!dialogue&&!HuntGuildRuntime.Visible&&WalkableDungeonRuntime.PromptVisible;
  bool dungeonHud=!previewSmoke&&!dialogue&&!HuntGuildRuntime.Visible&&WalkableDungeonRuntime.InDungeon;
  bool prompt=!previewSmoke&&!dialogue&&!HuntGuildRuntime.Visible&&((CastleGuildRuntime.Idle&&CastleGuildRuntime.Near)||roomPrompt||dungeonPrompt);
  bool feedback=!previewSmoke&&!dialogue&&!HuntGuildRuntime.Visible&&CastleGuildRuntime.FeedbackVisible;
  bool battleHud=!previewSmoke&&Combat.State is {Ready:true}&&((!Reforged2Runtime.CleanHudMode&&(Plugin.Options?.EnableBattleTacticalHud.Value==true||NightmareReworkRuntime.HasAnyActiveMechanics))||Reforged2Runtime.BannerVisible||Reforged2Runtime.ScannerVisible);
  bool warHud=!previewSmoke&&WarRuntime.Active&&!Reforged2Runtime.CleanHudMode&&Plugin.Options?.EnableBattleTacticalHud.Value==true;
  bool helpCard=!previewSmoke&&Reforged2Runtime.HelpCardVisible;
  bool bestiaryCard=!previewSmoke&&Reforged2Runtime.BestiaryVisible;
  if(smokeExitRequested||faulted||(!previewSmoke&&!dialogue&&!dungeonHud&&!helpCard&&!bestiaryCard&&!warHud&&!battleHud&&!prompt&&!feedback&&offer==null&&(!HuntGuildRuntime.Visible||(!HuntGuildRuntime.Context&&!HuntGuildRuntime.Preview))))return;
  try
  {
   var matrix=GUI.matrix;var color=GUI.color;
   try
   {
    float uiScale=Math.Max(1f,Math.Min(Screen.width/1280f,Screen.height/720f));
    float vw=Screen.width/uiScale,vh=Screen.height/uiScale;
    GUI.matrix=Matrix4x4.Scale(new Vector3(uiScale,uiScale,1f));GUI.color=Color.white;
    if(dungeonHud)
    {
     var fspec=CirculatingPathsRules.Floor(CirculatingPathsRuntime.CurrentFloor);
     string obj=CirculatingPathsRuntime.SummitCrystalReady?"Touch the Violet Crystal!"
         :CirculatingPathsRuntime.GuardianDefeatedThisFloor?$"Portal Unlocked -> Floor {CirculatingPathsRuntime.CurrentFloor+1}/6"
         :$"Guardian: {fspec.GuardianName}";
     string dText=$"SINDAR SPIRE  ·  {fspec.ShortTag}  ·  Orbs {CirculatingPathsRules.OrbProgressBar(CirculatingPathsRuntime.RedOrbsCollected)} ({CirculatingPathsRuntime.RedOrbsCollected}/8)  ·  {obj}";
     float dw=Math.Min(820,Math.Max(440,dText.Length*9.2f+72));
     var dbox=new Rect(18,14,dw,48);
     Window(dbox);
     Label(new(new(34,13,dw-68,24),dText,15,"gold"),dbox.x,dbox.y,1);
    }
    if(warHud)
    {
     string warText=$"WAR COMMAND · {Reforged2Rules.StanceTitle(ArmyProgressionRuntime.ActiveStance)} · {Reforged2Rules.MutatorTitle(ArmyProgressionRuntime.ActiveMutator)}"+(ArmyProgressionRuntime.ActiveDirective!=DrillDirective.None?$" · {ArmyProgressionRules.DirectiveTitle(ArmyProgressionRuntime.ActiveDirective)}":"");
     bool scenario=TrainingWar.ActiveSkirmish!=null;
     if(scenario&&timer.ElapsedMilliseconds-warSummaryAt>=250)
     {warSummaryAt=timer.ElapsedMilliseconds;warObjective=TrainingWar.ScenarioObjective;warProgress=TrainingWar.ScenarioProgress;}
     float ww=scenario?Math.Min(930,vw-48):Math.Min(780,Math.Max(380,warText.Length*10+72));
     var wbox=new Rect((vw-ww)/2,14,ww,scenario?107:48);
     Window(wbox);
     Label(new(new(30,12,ww-60,23),warText,scenario?14:16,"gold"),wbox.x,wbox.y,1);
     if(scenario)
     {
      Label(new(new(30,38,ww-60,38),warObjective,15),wbox.x,wbox.y,1);
      Label(new(new(30,79,ww-60,20),warProgress,13,"muted"),wbox.x,wbox.y,1);
     }
    }
    if(helpCard)
    {
     var led=ArmyProgressionRuntime.Current;
     var hr=Reforged2Rules.HunterRankForClears(led.HuntsCompleted);
     var bounty=Reforged2Rules.ActiveBounty(led.ActiveBountyIndex);
     float hw=520,hh=316;
     var hbox=new Rect(vw-hw-18,68,hw,hh);
     Window(hbox);
     Label(new(new(32,16,hw-64,26),"REFORGED NIGHTMARE GUIDE   (F3)",17,"gold"),hbox.x,hbox.y,1);
     Label(new(new(32,50,hw-64,124),
         "F2   Toggle Clean HUD Mode\nF4   Battle Scanner · Turn Order · Buffs · DPS\nF5   Bestiary -> Honors -> Dossier -> Treasures -> Off\nF6   Accept Local Field Hunt\n←/→  Fast Page-Flip in Castle Guild",15),hbox.x,hbox.y,1);
     string nemLine=led.ActiveNemesis is {} an?$"☠ Wanted: {an.Name} {an.Title} (T{an.Tier} · +{Reforged5Rules.NemesisCommendationReward(an.Tier)} Comm.)":$"Bounty: {bounty.Title} ({led.ActiveBountyProgress}/{bounty.Target})";
     Label(new(new(32,180,hw-64,44),nemLine,14,led.ActiveNemesis!=null?"alert":"gold"),hbox.x,hbox.y,1);
     Label(new(new(32,228,hw-64,72),
         $"Commendations: {led.Commendations}  ·  {Reforged2Rules.HunterRankTitle(hr)}  ·  Honors: {led.UnlockedHonors?.Count??0}/{Reforged2Rules.Honors.Length}\nStance: {Reforged2Rules.StanceTitle(ArmyProgressionRuntime.ActiveStance)}  ·  Mutator: {Reforged2Rules.MutatorTitle(ArmyProgressionRuntime.ActiveMutator)}\nUpgrades: {led.CastleUpgrades?.Count??0}/{Reforged2Rules.CastleUpgrades.Length}  ·  Streak: {Reforged2Runtime.WinStreak}  ·  Bestiary: {led.Bestiary?.Count??0}",14,"success"),hbox.x,hbox.y,1);
    }
    if(bestiaryCard)
    {
     var led=ArmyProgressionRuntime.Current;
     if(Reforged2Runtime.BestiaryViewMode==4)
     {
      string? key=led.TreasureJournal?.Keys.LastOrDefault();var p=TreasureRuntime.Catalogue.Profiles.FirstOrDefault(x=>x.Key==key);
      var box=new Rect(18,68,580,358);Window(box);
      Label(new(new(28,16,524,30),"TREASURE BESTIARY",21,"gold"),box.x,box.y,1);
      if(p==null)Label(new(new(28,62,524,160),"Win ordinary walking battles to record regional treasures.\n\nFull journal: Guild → Tactician's Codex → Bestiary.\n\nUnknown items stay ??? until native inventory acceptance.",17),box.x,box.y,1);
      else
      {
       var entry=ArmyProgressionRuntime.TreasureSnapshot(p.Key);string habitat=TreasureRuntime.Catalogue.Regions.Single(r=>r.TableId==p.TableId).Name;
       Label(new(new(28,53,524,30),p.Name,20),box.x,box.y,1);
       Label(new(new(28,86,524,36),$"{habitat} · Defeated: {entry.Defeated}",16,"muted"),box.x,box.y,1);
       var lines=TreasureRules.DiscoveryLines(TreasureRuntime.Catalogue,p,entry.Obtained);
       for(int i=0;i<4;i++)Label(new(new(28,130+i*39,524,38),lines[i],16,i==3?"gold":"body"),box.x,box.y,1);
       int total=p.Rewards.SelectMany(x=>x).Distinct().Count(),known=p.Rewards.SelectMany(x=>x).Distinct().Count(id=>entry.Obtained.Contains(id));
       Label(new(new(28,293,524,43),$"Discovered: {known}/{total} · Full journal at the Guild · F5: close",15,"muted"),box.x,box.y,1);
      }
     }
     else if(Reforged2Runtime.BestiaryViewMode==3)
     {
      var roster=ArmyProgressionRuntime.RosterSnapshot().Take(6).ToArray();
      int hallClears=led.HallRecords?.Values.Count(r=>r.OriginalCleared||r.NightmareCleared)??0;
      float dw=560,dh=118+Math.Max(1,roster.Length)*32;
      var dbox=new Rect(18,68,dw,dh);
      Window(dbox);
      Label(new(new(32,16,dw-64,26),$"COMMANDER'S DOSSIER  ({led.Commanders.Count} Enlisted · {hallClears} Hall Medals)",16,"gold"),dbox.x,dbox.y,1);
      Label(new(new(32,44,dw-64,20),$"Drills: {led.TotalDrillsWon} ({led.TotalVeteranDrillsWon} Vet) · Story Wars: {led.TotalStoryWarsWon} · Hall NM: {led.HallNightmareClears}  (F5)",13,"muted"),dbox.x,dbox.y,1);
      if(roster.Length==0)
       Label(new(new(32,76,dw-64,24),"Win an Army Training Drill or Skirmish to enlist commanders!",15),dbox.x,dbox.y,1);
      else
      {
       for(int ci=0;ci<roster.Length;ci++)
       {
        var c=roster[ci];
        var rk=ArmyProgressionRules.RankForXp(c.Xp);
        float ry=76+ci*32;
        Label(new(new(32,ry,dw-230,22),$"{c.Name}  ·  {ArmyProgressionRules.RankTitle(rk)}",15),dbox.x,dbox.y,1);
        Label(new(new(dw-196,ry,164,22),$"{c.Xp} XP · {ArmyProgressionRules.DoctrineTitle(c.Doctrine)}",14,"success"),dbox.x,dbox.y,1);
       }
      }
     }
     else if(Reforged2Runtime.BestiaryViewMode==2)
     {
      int unlockedCount=led.UnlockedHonors?.Count??0;
      float hw2=580,hh2=98+((Reforged2Rules.Honors.Length+1)/2)*30;
      var hbox2=new Rect(18,68,hw2,hh2);
      Window(hbox2);
      Label(new(new(32,16,hw2-64,26),$"DUNAN HONORS  ({unlockedCount}/{Reforged2Rules.Honors.Length} Unlocked · +2 Comm. Each)",16,"gold"),hbox2.x,hbox2.y,1);
      Label(new(new(32,44,hw2-64,20),"F5 again for Army Dossier · Combos: "+led.TotalCombosLanded+" · S-Ranks: "+led.TotalSRanks+" · Overdrives: "+led.TotalOverdrivesTriggered,13,"muted"),hbox2.x,hbox2.y,1);
      for(int hi=0;hi<Reforged2Rules.Honors.Length;hi++)
      {
       var h=Reforged2Rules.Honors[hi];
       bool got=led.UnlockedHonors?.Contains(h.Id)==true;
       float colX=(hi%2==0)?32:hw2/2+8;
       float rowY=74+(hi/2)*30;
       Label(new(new(colX,rowY,hw2/2-40,24),(got?"★ ":"○ ")+h.Title,14,got?"success":"muted"),hbox2.x,hbox2.y,1);
      }
     }
     else
     {
      var entries=ArmyProgressionRuntime.BestiarySnapshot();
      int totalSpecies=entries.Length;
      int totalKills=entries.Sum(e=>e.Kills);
      int totalApex=entries.Sum(e=>e.ApexKills);
      int nextMilestone=(totalSpecies/10+1)*10;
      int shown=Math.Min(8,totalSpecies);
      float bw=528,bh=110+Math.Max(1,shown)*34;
      var bbox=new Rect(18,68,bw,bh);
      Window(bbox);
      Label(new(new(32,16,bw-64,26),$"HUNTER'S BESTIARY  ({totalSpecies} Species · Next +1 Comm: {totalSpecies}/{nextMilestone})",16,"gold"),bbox.x,bbox.y,1);
      Label(new(new(32,44,bw-64,20),$"Kills: {totalKills:N0} · Apex: {totalApex} · Guild Codex: Treasure Bestiary",13,"muted"),bbox.x,bbox.y,1);
      if(shown==0)
       Label(new(new(32,76,bw-64,24),"No enemies catalogued yet. Win battles to fill your Bestiary!",15),bbox.x,bbox.y,1);
      else
      {
       for(int i=0;i<shown;i++)
       {
        var be=entries[i];
        float ry=76+i*34;
        string apexStr=be.ApexKills>0?$"  ★{be.ApexKills} Apex":"";
        Label(new(new(32,ry,bw-184,22),$"{be.Name}{(be.HighestLevel>0?$" Lv{be.HighestLevel}":"")}  ({be.WeaknessHint})",15),bbox.x,bbox.y,1);
        Label(new(new(bw-146,ry,114,22),$"{be.Kills} kills{apexStr}",14,"success"),bbox.x,bbox.y,1);
       }
      }
     }
    }
    if(!previewSmoke&&!dialogue&&!battleHud&&!prompt&&!feedback&&offer==null&&!HuntGuildRuntime.Visible)return;
    if(dialogue&&CastleGuildRuntime.Dialogue.Script is {} dScript)
    {
     var dlg=CastleGuildRuntime.Dialogue;
     if(dScript.RoleTitle.Contains("Tower of Circulating Paths")||dScript.RoleTitle.Contains("Sajah Summit"))
     {
      float mw=580,mh=312;
      var mbox=new Rect(60,32,mw,mh);
      Window(mbox);
      Label(new(new(34,18,mw-68,26),$"TOWER OF CIRCULATING PATHS  ·  CYCLE {CirculatingPathsRuntime.CycleRank}",17,"gold"),mbox.x,mbox.y,1);
      // Left column: vertical 6-floor Sindar spire map (Floor 6 at top -> Floor 1 at bottom)
      for(int f=CirculatingPathsRules.TotalFloors;f>=1;f--)
      {
       var fs=CirculatingPathsRules.Floor(f);
       float fy=56+(CirculatingPathsRules.TotalFloors-f)*38;
       bool isCur=f==CirculatingPathsRuntime.CurrentFloor&&!CirculatingPathsRuntime.SummitCrystalReady;
       bool cleared=f<CirculatingPathsRuntime.CurrentFloor||(f==CirculatingPathsRuntime.CurrentFloor&&CirculatingPathsRuntime.GuardianDefeatedThisFloor)||CirculatingPathsRuntime.SummitCrystalReady;
       string prefix=isCur?"► ":cleared?"✓ ":"· ";
       string tone=isCur?"gold":cleared?"success":"muted";
       if(isCur)Fill(new Rect(mbox.x+24,mbox.y+fy-2,204,30),new Color(.90f,.72f,.24f,.18f));
       Label(new(new(30,fy,196,26),prefix+fs.ShortTag,16,tone),mbox.x,mbox.y,1);
      }
      // Vertical divider
      Fill(new Rect(mbox.x+240,mbox.y+54,2,mh-74),new Color(.88f,.75f,.42f,.45f));
      // Right column: 8 Red Orb Sockets, Active Blessings & Current Guardian Intel
      int orbs=CirculatingPathsRuntime.RedOrbsCollected;
      Label(new(new(256,56,300,22),$"RED ORB SOCKETS  ({orbs}/{CirculatingPathsRules.TotalRedOrbs})",14,"gold"),mbox.x,mbox.y,1);
      for(int oi=0;oi<CirculatingPathsRules.TotalRedOrbs;oi++)
      {
       float ox=mbox.x+258+oi*34;
       float oy=mbox.y+84;
       bool lit=oi<orbs;
       Fill(new Rect(ox,oy,24,24),lit?new Color(.92f,.16f,.22f,.96f):new Color(.12f,.14f,.22f,.90f));
       Fill(new Rect(ox+4,oy+4,16,16),lit?new Color(1f,.48f,.44f,.95f):new Color(.06f,.08f,.14f,.95f));
      }
      var curSpec=CirculatingPathsRules.Floor(CirculatingPathsRuntime.CurrentFloor);
      Label(new(new(256,122,300,22),"STAIRWELL GUARDIAN",13,"muted"),mbox.x,mbox.y,1);
      Label(new(new(256,142,300,24),$"{curSpec.GuardianName}  ({new string('◆',curSpec.Shields)})",15,"alert"),mbox.x,mbox.y,1);
      Label(new(new(256,166,300,22),$"{curSpec.GuardianMechanicName}: {curSpec.GuardianMechanicDesc}",13),mbox.x,mbox.y,1);
      Label(new(new(256,200,300,22),"ACTIVE SPIRE BLESSINGS",13,"muted"),mbox.x,mbox.y,1);
      string blessLine=CirculatingPathsRuntime.ActiveBlessings.Count==0
          ?"None yet — visit floor shrines!"
          :string.Join("\n",CirculatingPathsRuntime.ActiveBlessings.Select(id=>CirculatingPathsRules.FindBlessing(id) is {} b?$"★ {b.Name}: {b.Summary}":id));
      Label(new(new(256,220,300,74),blessLine,13,CirculatingPathsRuntime.ActiveBlessings.Count>0?"success":"muted"),mbox.x,mbox.y,1);
     }
     float width=Math.Min(1020,vw-120);
     float height=166;
     var box=new Rect((vw-width)/2,vh-height-30,width,height);
     Window(box);
     string plateText=dScript.Speaker;
     float plateW=Math.Min(560,Math.Max(240,plateText.Length*13+84));
     var plate=new Rect(box.x+20,box.y-38,plateW,48);
     Window(plate);
     Label(new(new(34,12,plateW-68,26),plateText,20,"gold"),plate.x,plate.y,1);
     Label(new(new(36,28,width-72,94),dlg.VisiblePageText(),23),box.x,box.y,1);
     float bobY=Mathf.Sin(Time.unscaledTime*6f)*3f;
     var cur=GuildVisualResources.Cursor;
     if(!dlg.AtChoices)
     {
      Label(new(new(36,height-32,200,22),$"{dlg.PageIndex+1} / {dScript.Pages.Length}",14,"muted"),box.x,box.y,1);
      if(cur!=null)GUI.DrawTexture(new Rect(box.x+width-46,box.y+height-36+bobY,22,20),cur.texture,ScaleMode.StretchToFill,true);
      else Label(new(new(width-46,height-36+bobY,26,24),"▼",18,"gold"),box.x,box.y,1);
     }
     else
     {
      int maxLen=dScript.Choices.Max(c=>c.Label.Length);
      float cw=Math.Min(600,Math.Max(420,maxLen*10.5f+92));
      float ch=48+dScript.Choices.Length*42;
      var cbox=new Rect(box.x+width-cw,box.y-ch-12,cw,ch);
      Window(cbox);
      float bobX=Mathf.Sin(Time.unscaledTime*7f)*3f;
      for(int ci=0;ci<dScript.Choices.Length;ci++)
      {
       float ry=24+ci*42;
       if(ci==dlg.ChoiceFocus)
       {
        EnsureGradients();
        GUI.DrawTexture(new Rect(cbox.x+22,cbox.y+ry,cw-44,36),rowGradTex!,ScaleMode.StretchToFill,true);
        Fill(new Rect(cbox.x+22,cbox.y+ry,4,36),new Color(.96f,.82f,.44f,.95f));
        if(cur!=null)GUI.DrawTexture(new Rect(cbox.x+30+bobX,cbox.y+ry+8,20,18),cur.texture,ScaleMode.StretchToFill,true);
       }
       Label(new(new(56,ry+6,cw-82,26),dScript.Choices[ci].Label,18,ci==dlg.ChoiceFocus?"gold":"normal"),cbox.x,cbox.y,1);
      }
     }
     return;
    }
    if(battleHud)
    {
     if(!Reforged2Runtime.CleanHudMode&&Plugin.Options?.EnableBattleTacticalHud.Value==true)
     {
      int[] party=StarBondRuntime.FieldParty();
      var active=StarBondRules.Catalogue.Where(b=>StarBondRules.Includes(b,party)).Select(b=>b.Title).ToArray();
      int morale=ArmyProgressionRuntime.Current.MoraleBonusCharges;
      var parts=new List<string>(4);
      if(Reforged2Runtime.NemesisBattleActive)parts.Add("☠ NEMESIS");
      else if(SuperbossRuntime.BattleInProgress&&SuperbossRuntime.Active is {} sba)parts.Add($"★ {sba.Name}");
      else if(CirculatingPathsRuntime.BattleInProgress)parts.Add($"SPIRE F{CirculatingPathsRuntime.CurrentFloor}/6");
      else if(TowerOfDunanRuntime.BattleInProgress)parts.Add($"TOWER FL.{TowerOfDunanRuntime.CurrentFloor}");
      else if(Reforged2Runtime.ApexBattleActive)parts.Add($"⚠ APEX {Reforged2Rules.ApexAffixShort(Reforged2Runtime.ActiveApexAffix)}");
      if(active.Length>0)parts.Add("★ "+string.Join(" · ",active.Take(2)));
      if(Reforged2Runtime.MomentumEnabled)parts.Add(Reforged2Runtime.OverdriveActive()?"★ OVERDRIVE!":$"Mom {Reforged2Runtime.MomentumAt()}%");
      if(Reforged2Runtime.WinStreak>=3)parts.Add($"Streak x{Reforged2Runtime.WinStreak}");
      if(morale>0)parts.Add($"Morale +{morale}");
      // Only show the corner pill when real combat state is active — never nag with "F4 Scan · F3 Guide"
      if(parts.Count>0)
      {
       string text=string.Join("  ·  ",parts);
       float w=Math.Min(640,Math.Max(260,text.Length*9.5f+72));
       var pill=new Rect(vw-w-18,14,w,46);
       Window(pill);
       Label(new(new(32,12,w-64,24),text,15,Reforged2Runtime.OverdriveActive()?"success":"gold"),pill.x,pill.y,1);
      }
     }
     var feedLines=Reforged2Runtime.ActiveFeed();
     if(feedLines.Length>0)
     {
      // Single clean Suikoden II-style battle callout banner instead of 3 stacked boxes
      var fl=feedLines[^1];
      float bw=Math.Min(720,Math.Max(320,fl.Text.Length*11.2f+76));
      var banner=new Rect((vw-bw)/2,14,bw,48);
      Window(banner);
      Label(new(new(34,13,bw-68,24),fl.Text,17,fl.Tone),banner.x,banner.y,1);
     }
     if(!Reforged2Runtime.CleanHudMode&&!Reforged2Runtime.ScannerVisible&&NightmareReworkRuntime.HasAnyActiveMechanics&&Framework.Singleton<BATTLE_WORK>.instance is {} liveBw&&liveBw.pm_data is {} liveUnits)
     {
      var activeEnemies=liveUnits.Where(u=>u!=null&&!u.IsPlayer&&u.hp>0&&!u.IsDead&&NightmareReworkRuntime.StateFor(u) is {MaxShields:>0} or {Charging:true}).Take(4).ToArray();
      if(activeEnemies.Length>0)
      {
       string hdr=NightmareReworkRuntime.ActivePackTrait!=PackTrait.None
           ?$"⚔ {NightmareReworkRules.PackTraitTitle(NightmareReworkRuntime.ActivePackTrait)}"
           :NightmareReworkRuntime.ActiveZoneHazard!=ZoneHazard.Calm
           ?$"☁ {NightmareReworkRules.ZoneHazardTitle(NightmareReworkRuntime.ActiveZoneHazard)}"
           :"GUARD SHIELDS";
       float cw=460,ch=54+activeEnemies.Length*24;
       // Dock bottom-right: completely clear of native top-left Fight menu, bottom-left Enemy Name, and top-right Party HP
       var cbox=new Rect(vw-cw-18,vh-ch-18,cw,ch);
       Window(cbox);
       Label(new(new(30,14,cw-60,22),hdr,14,"gold"),cbox.x,cbox.y,1);
       for(int ci=0;ci<activeEnemies.Length;ci++)
       {
        var ce=activeEnemies[ci]!;
        var st=NightmareReworkRuntime.StateFor(ce)!;
        bool stag=NightmareReworkRuntime.IsStaggered(st,liveBw.battle_kaisuu);
        int shields=st.ShieldsAt(liveBw.battle_kaisuu);
        string eName=Reforged2Runtime.ResolveEnemyDisplayName(ce,out _);
        string pips=stag?"[STAGGERED +50% DMG]":st.Charging?"[⚠ CHARGING — BREAK/DEFEND]":new string('◆',shields)+new string('◇',Math.Max(0,st.MaxShields-shields));
        Label(new(new(30,38+ci*24,cw-60,22),$"{eName}  {pips}",13,stag?"success":st.Charging?"alert":"gold"),cbox.x,cbox.y,1);
       }
      }
     }
     if(Reforged2Runtime.ScannerVisible&&Framework.Singleton<BATTLE_WORK>.instance?.pm_data is {} pmUnits)
     {
      var enemies=pmUnits.Where(u=>u!=null&&!u.IsPlayer&&u.hp>0&&!u.IsDead).Take(6).ToArray();
      if(enemies.Length>0)
      {
       float sw=524,sh=66+enemies.Length*56;
       // Dock bottom-right so native top-left Fight/Let Go/Bribe/Auto menu and top-right Party HP are never covered
       var scanBox=new Rect(vw-sw-18,vh-sh-18,sw,sh);
       Window(scanBox);
       string scanHeader=Reforged2Runtime.NemesisBattleActive
           ?$"TACTICAL SCANNER  [☠ NEMESIS · {Reforged2Rules.ApexAffixShort(Reforged2Runtime.ActiveApexAffix)}]  (F4)"
           :TowerOfDunanRuntime.BattleInProgress
           ?$"TACTICAL SCANNER  [TOWER FL.{TowerOfDunanRuntime.CurrentFloor}]  (F4)"
           :Reforged2Runtime.ApexBattleActive
           ?$"TACTICAL SCANNER  [APEX · {Reforged2Rules.ApexAffixShort(Reforged2Runtime.ActiveApexAffix)}]  (F4)"
           :"TACTICAL SCANNER   (F4)";
       Label(new(new(32,16,sw-64,26),scanHeader,17,"gold"),scanBox.x,scanBox.y,1);
       for(int i=0;i<enemies.Length;i++)
       {
        var e=enemies[i]!;
        string displayName=Reforged2Runtime.ResolveEnemyDisplayName(e,out string role);
        int lv=e.monster_data?.level??0;
        string weak=e.calc_para is {Length:>3}?Reforged2Rules.TacticalWeaknessHint(e.calc_para[2],e.calc_para[3]):"Balanced";
        string statusTag=((e.status&b_game_h.STATUS_SLEEP)!=0?" [SLP]":"")+((e.status&b_game_h.STATUS_POISON)!=0?" [PSN]":"");
        int brk=Reforged2Runtime.ArmorBreakStacksFor(e);
        if(brk>0)statusTag+=$" [BRK x{brk}]";
        if(NightmareReworkRuntime.StateFor(e) is {} nst)
        {
         int turn=Framework.Singleton<BATTLE_WORK>.instance?.battle_kaisuu??0;
         bool stag=NightmareReworkRuntime.IsStaggered(nst,turn);
         int shields=nst.ShieldsAt(turn);
         if(stag)statusTag+=" [STAGGERED]";
         else if(nst.Charging)statusTag+=" [⚠ CHARGING]";
         else if(shields>0)statusTag+=" "+new string('◆',shields);
        }
        float hpFrac=e.max_hp>0?Math.Clamp((float)e.hp/e.max_hp,0f,1f):0f;
        float ry=50+i*56;
        Label(new(new(32,ry,sw-198,24),$"{displayName}{(lv>0?$" Lv{lv}":"")}{statusTag}",16),scanBox.x,scanBox.y,1);
        Label(new(new(sw-162,ry+1,130,22),$"{e.hp} / {e.max_hp}",15,"gold"),scanBox.x,scanBox.y,1);
        Label(new(new(32,ry+21,sw-64,18),$"{role}  ·  {weak}",14,"muted"),scanBox.x,scanBox.y,1);
        Fill(new Rect(scanBox.x+32,scanBox.y+ry+40,sw-64,9),new Color(.04f,.07f,.16f,.95f));
        Fill(new Rect(scanBox.x+34,scanBox.y+ry+42,(sw-68)*hpFrac,5),hpFrac<=0.25f?new Color(.95f,.35f,.30f,.98f):hpFrac<=0.50f?new Color(.96f,.76f,.32f,.98f):new Color(.38f,.90f,.58f,.98f));
       }
       var bwInst=Framework.Singleton<BATTLE_WORK>.instance;
       var (frontAlive,backAlive)=Reforged2Runtime.FormationCounts(bwInst);
       var partyBuffs=Reforged2Runtime.PartyBuffSummary(bwInst);
       var turnOrder=Reforged2Runtime.TurnOrderPreview(bwInst);
       var dpsList=Reforged2Runtime.PartyDpsSummary();
       var formTags=new List<string>(3);
       if(frontAlive>=3)formTags.Add("Phalanx (-6% Front DMG)");
       if(backAlive>=3)formTags.Add("Crossfire (+6% Back DMG)");
       if(Reforged2Runtime.ActiveTalentSet!=TalentSetBonus.None)formTags.Add("★ "+Reforged5Rules.TalentSetTitle(Reforged2Runtime.ActiveTalentSet));
       if(Reforged2Rules.IsLastStandActive(Reforged2Runtime.KoAllyCount(bwInst)))formTags.Add("LAST STAND (+15% ATK/-10% Taken)");
       if(formTags.Count>0||partyBuffs.Length>0||turnOrder.Length>0||dpsList.Length>0)
       {
        float ph=48+(turnOrder.Length>0?22:0)+(formTags.Count>0?22:0)+Math.Min(3,partyBuffs.Length)*19+(dpsList.Length>0?22+Math.Min(4,dpsList.Length)*19:0);
        // Place Party Buffs / Turn Order / DPS to the left of the Scanner at bottom-center (clear of bottom-left Enemy Name box)
        // or directly above the Scanner if the viewport is narrow
        bool canPlaceLeft=scanBox.x-sw-14>=330;
        var pbox=canPlaceLeft
            ? new Rect(scanBox.x-sw-12,vh-ph-18,sw,ph)
            : new Rect(vw-sw-18,Math.Max(72,scanBox.y-ph-8),sw,ph);
        Window(pbox);
        Label(new(new(32,14,sw-64,22),"PARTY BUFFS, TURN ORDER & LIVE DPS",14,"gold"),pbox.x,pbox.y,1);
        float cy=38;
        if(turnOrder.Length>0){Label(new(new(32,cy,sw-64,20),"SPD: "+string.Join(" > ",turnOrder),12,"muted"),pbox.x,pbox.y,1);cy+=22;}
        if(formTags.Count>0){Label(new(new(32,cy,sw-64,20),string.Join("  ·  ",formTags),13,"success"),pbox.x,pbox.y,1);cy+=22;}
        for(int bi=0;bi<Math.Min(3,partyBuffs.Length);bi++){Label(new(new(32,cy,sw-64,18),partyBuffs[bi],12),pbox.x,pbox.y,1);cy+=19;}
        if(dpsList.Length>0)
        {
         Label(new(new(32,cy+2,sw-64,18),"LIVE BATTLE DAMAGE",12,"gold"),pbox.x,pbox.y,1);cy+=20;
         for(int di=0;di<Math.Min(4,dpsList.Length);di++)
         {
          var d=dpsList[di];
          Label(new(new(32,cy,sw-158,18),$"{d.Name}  ({(int)Math.Round(d.Share*100)}%)",12),pbox.x,pbox.y,1);
          Label(new(new(sw-124,cy,92,18),$"{d.Damage:N0}",12,"gold"),pbox.x,pbox.y,1);
          cy+=19;
         }
        }
       }
      }
     }
     return;
    }
    if(prompt||feedback||offer!=null)
    {
     float width=Math.Min(1000,vw-120);
     float height=138;
     var box=new Rect((vw-width)/2,vh-height-30,width,height);
     Window(box);
     if(offer!=null)
      Label(new(new(32,26,width-64,84),$"Local contract: {offer.Name}\nF6 or hold L1 and press R1 to accept",22),box.x,box.y,1);
     else if(feedback)
      Label(new(new(32,26,width-64,84),CastleGuildRuntime.FeedbackText,22),box.x,box.y,1);
     else
     {
      var (header,greeting)=dungeonPrompt
          ? WalkableDungeonRuntime.ActivePromptBanner()
          : GuildPresentation.NpcBanner(CastleGuildRuntime.Quest.State,CastleGuildRuntime.Contract,
              ArmyProgressionRuntime.Current.MoraleBonusCharges,ArmyProgressionRuntime.Current.Commanders.Count,
              ArmyProgressionRuntime.Enabled,roomPrompt?CastleRoomNpcRuntime.ActiveRole:CastleGuildRuntime.ActiveNpc);
      // Classic Suikoden II floating Speaker Nameplate perched on top-left of dialogue box
      float plateW=Math.Min(500,Math.Max(240,header.Length*12+80));
      var plate=new Rect(box.x+20,box.y-38,plateW,46);
      Window(plate);
      Label(new(new(34,11,plateW-68,26),header,19,"gold"),plate.x,plate.y,1);
      Label(new(new(34,26,width-68,72),greeting,23),box.x,box.y,1);
      float bobY=previewSmoke?0f:Mathf.Sin(Time.unscaledTime*6f)*3f;
      var cur=GuildVisualResources.Cursor;
      if(cur!=null)GUI.DrawTexture(new Rect(box.x+width-46,box.y+height-34+bobY,22,20),cur.texture,ScaleMode.StretchToFill,true);
      else Label(new(new(width-210,height-34,184,24),"▼  Confirm to speak",16,"gold"),box.x,box.y,1);
     }
     if(previewSmoke)CapturePreview();
     return;
    }

    GUI.matrix=Matrix4x4.identity;
    var menu=CastleGuildRuntime.Menu;
    bool developer=!CastleGuildRuntime.Modal&&!previewSmoke;
    var page=developer ? GuildPage.Hunts : menu.Page;
    int focus=developer ? HuntGuildRuntime.DeveloperFocus : menu.Focus;
    int drill=menu.Drill;
    if(previewSmoke)
    {
     var screen=SmokeScreens[smokeScreen];
     (page,focus,drill)=(screen.Page,screen.Focus,screen.Drill);
    }
    var view=MenuView(page,focus,drill,HuntGuildRuntime.Preview||HuntGuildRuntime.RenderSmoke,developer);
    if(string.IsNullOrEmpty(view.Breadcrumb))view=view with{Breadcrumb=GuildMenuNavigation.Breadcrumb(page)};
    float scale=GuildRebornScreen.Scale(Screen.width,Screen.height);
    float x=(Screen.width-GuildRebornScreen.Width*scale)/2,y=(Screen.height-GuildRebornScreen.Height*scale)/2;
    // Soft full-screen dim vignette so the Castle Guild windows pop like native Suikoden II menus
    if(!previewSmoke)Fill(new Rect(0,0,Screen.width,Screen.height),new Color(.01f,.02f,.06f,.32f));
    foreach(var box in GuildRebornScreen.Panels(view))
     Window(ToRect(box,x,y,scale));

    // Layered Suikoden II Detail Panel accents: Header band, Gold divider, Spoils plaque
    EnsureGradients();
    var detailBand=GuildRebornScreen.DetailBand(view);
    Fill(ToRect(detailBand,x,y,scale),new Color(.02f,.05f,.14f,.45f));
    Fill(ToRect(new(detailBand.X+8,detailBand.Y+detailBand.H,detailBand.W-16,2),x,y,scale),new Color(.88f,.75f,.42f,.68f));
    if(view.Reward.Length>0)
    {
     var plaque=GuildRebornScreen.RewardPlaque(view);
     GUI.DrawTexture(ToRect(plaque,x,y,scale),plaqueGradTex!,ScaleMode.StretchToFill,true);
     Fill(ToRect(new(plaque.X,plaque.Y,4,plaque.H),x,y,scale),new Color(.95f,.80f,.42f,.90f));
    }
    if(view.Condition.Length>0)Fill(ToRect(GuildRebornScreen.ConditionBox(view),x,y,scale),new Color(.02f,.04f,.12f,.42f));

    // Glowing gradient highlight + gold left accent bar on selected list row
    var row=GuildRebornScreen.Row(view,view.Focus);
    var rowRect=ToRect(row,x,y,scale);
    GUI.DrawTexture(rowRect,rowGradTex!,ScaleMode.StretchToFill,true);
    Fill(ToRect(new(row.X,row.Y,4,row.H),x,y,scale),new Color(.96f,.82f,.44f,.95f));
    Fill(ToRect(new(row.X+7,row.Y+row.H-1,row.W-14,1),x,y,scale),new Color(.90f,.76f,.44f,.72f));
    float bob=previewSmoke?0f:Mathf.Sin(Time.unscaledTime*7f)*3f;
    var cursor=GuildVisualResources.Cursor;
    if(cursor!=null)GUI.DrawTexture(ToRect(new(row.X+7+bob,row.Y+12,17,19),x,y,scale),cursor.texture,ScaleMode.StretchToFill,true);
    else Label(new(new(row.X+7+bob,row.Y+8,20,24),">",20,"gold"),x,y,scale);
    if(view.ProgressFraction is float frac)
    {
     var barTrack=new GuildBox(415,533,730,6);
     Fill(ToRect(barTrack,x,y,scale),new Color(.04f,.07f,.16f,.95f));
     Fill(ToRect(new(barTrack.X+2,barTrack.Y+2,(barTrack.W-4)*Math.Clamp(frac,0f,1f),barTrack.H-4),x,y,scale),new Color(.98f,.82f,.38f,.98f));
    }
    foreach(var line in GuildRebornScreen.Text(view))Label(line,x,y,scale);
    HuntGuildRuntime.Drawn();
    if(previewSmoke)CapturePreview();
   }
   finally{GUI.matrix=matrix;GUI.color=color;}
  }
  catch(Exception e){faulted=true;HuntGuildRuntime.RenderFailed(e);}
 }
 void CapturePreview()
 {
  smokePaints++;
  if(smokeCapturePending||timer.ElapsedMilliseconds<nextCaptureAt)return;
  var file=SmokeScreens[smokeScreen].File;
  smokeCapturePending=true;smokeCaptureFrame=Time.frameCount;
  ScreenCapture.CaptureScreenshot(Path.Combine(HuntGuildRuntime.CaptureDirectory!,file));
  Plugin.Logger.LogInfo($"Guild preview painted {file} at {Screen.width}x{Screen.height}.");
  nextCaptureAt=timer.ElapsedMilliseconds+700;
 }
}
