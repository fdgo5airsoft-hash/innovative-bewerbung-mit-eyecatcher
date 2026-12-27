using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Web.Script.Serialization;
using System.Xml.Serialization;

namespace Bewerbungsagent {
    public class ApplicationRecord {
        public string Id = "", Company = "", Role = "", Description = "", Industry = "auto", Sheet = "", Subject = "", Draft = "", Status = "Entwurf";
        public string JobUrl = "", Location = "", Recommendation = "";
        public DateTime Updated = DateTime.Now;
    }
    public sealed class Evidence {
        public readonly string Title, Pattern, Text, Source, Sentence;
        public Evidence(string title, string pattern, string text, string source, string sentence) { Title=title; Pattern=pattern; Text=text; Source=source; Sentence=sentence; }
    }
    public sealed class MatchResult {
        public Evidence Evidence;
        public string Keyword;
        public MatchResult(Evidence evidence, string keyword) { Evidence=evidence; Keyword=keyword; }
    }
    public sealed class AnalysisResult {
        public string Sheet;
        public List<MatchResult> Matches = new List<MatchResult>();
    }
    public static class Agent {
        public static readonly string[] SheetIds = {"angebot","typenschild","beipackzettel"};
        public static readonly string[] SheetNames = {"Angebot — Software & IT","Typenschild — Industrie & Mittelstand","Beipackzettel — Pharma & Gesundheit"};
        public static readonly string[] PdfNames = {"Angebot_Sascha_Brune.pdf","Typenschild_Sascha_Brune.pdf","Beipackzettel_Sascha_Brune.pdf"};
        private static readonly string[][] Terms = {
            new [] {"software","\\bsaas\\b","it-dienstleistung","systemhaus","softwareanbieter"},
            new [] {"maschinenbau","produktion","fertigung","industrie","anlagenbau","nutzfahrzeug"},
            new [] {"pharma","dental","medizin","gesundheit","apotheke","arzneimittel"}
        };
        private static readonly Evidence[] EvidenceItems = {
            new Evidence("KI-Kompetenz", @"\bki\b|künstliche intelligenz|artificial intelligence|\bai\b|chatgpt|gemini|llm", "Zertifizierter KI-Manager (DEKRA, 11/2026); KI-Tools im Arbeitsalltag.", "Profil / DEKRA-Zertifikat", "Als zertifizierter KI-Manager bringe ich aktuelles KI-Wissen und praktische Erfahrung im Einsatz von KI-Werkzeugen mit."),
            new Evidence("Systemeinführung", @"systemeinführung|implementierung|rollout|key[ -]?user|change management|softwareeinführung", "Key User bei einer CRM-Einführung von Projektbeginn an; Einführung einer Telefonanlage.", "A. Pflüger", "Bei einer CRM-Einführung habe ich als Key User von Projektbeginn an mitgewirkt."),
            new Evidence("Schulung und Onboarding", @"schulung|training|onboarding|anwendungsbetreuung|enablement", "Pharma-Außendienst nach CRM-Einführung geschult und unterstützt.", "A. Pflüger", "Nach der CRM-Einführung habe ich den Pharma-Außendienst geschult und bei der Anwendung unterstützt."),
            new Evidence("ERP und CRM", @"\berp\b|\bcrm\b|dynamics|business central|sage|warenwirtschaft", "Microsoft Dynamics NAV / Business Central, Sage Office Line und CRM aus Anwendersicht.", "Profil / JR Industries / A. Pflüger", "Ich kenne ERP- und CRM-Systeme aus der Anwenderpraxis, darunter Dynamics NAV, Business Central und Sage Office Line."),
            new Evidence("Kundenservice und Vertrieb", @"customer success|kundenbetreuung|kundenservice|vertrieb|account management|kundenberatung|auftragsabwicklung|kundenkontakt|serviceberatung", "Über 25 Jahre Berufspraxis, u. a. B2B-Kundenbetreuung und Auftragsabwicklung.", "Werdegang", "Meine langjährige Berufspraxis in Kundenbetreuung, Vertrieb und Auftragsabwicklung hilft mir, Kundenbedürfnisse aus dem Alltag heraus zu verstehen."),
            new Evidence("Prozesse und Projekte", @"prozessmanagement|prozessoptimierung|projektkoordination|projektmanagement|ablauforganisation|prozessverantwortung", "Mitarbeit bei der Einführung von Prozessmanagement; Kunden- und Vertriebsprojekte bis 250.000 €.", "A. Pflüger / Flötotto", "Ich habe an der Einführung von Prozessmanagement mitgewirkt und Kunden- und Vertriebsprojekte begleitet."),
            new Evidence("Disposition", @"disposition|einsatzplanung|servicetechniker|servicekoordination", "Einsatzplanung für sechs Servicetechniker und Abstimmung mit Industriepartnern.", "van der Ven Dental", "Im Dentalbereich war ich für die operative Einsatzplanung von sechs Servicetechnikern zuständig."),
            new Evidence("Internationales Umfeld", @"international|englisch|export|zoll|\benglish\b", "Englisch verhandlungssicher, Erfahrung mit internationalen Kunden, Zoll und Export.", "JR Industries / Flötotto", "Ich bringe Erfahrung mit internationalen Kunden, englischer Korrespondenz sowie Zoll und Export mit."),
            new Evidence("Versandorganisation / Teamführung", @"lagerleitung|versandorganisation|versandbereich|lagerstruktur|teamführung|personalführung", "Versandbereich von Grund auf aufgebaut; rund zehn Mitarbeitende geführt.", "Orthim", "Bei Orthim habe ich einen Versandbereich von Grund auf aufgebaut und rund zehn Mitarbeitende geführt.")
        };
        private const RegexOptions Options = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
        public static AnalysisResult Analyze(string role, string description, string industry) {
            var result = new AnalysisResult();
            string text = role + " " + description;
            foreach (var e in EvidenceItems) {
                var m = Regex.Match(text, e.Pattern, Options);
                if (m.Success) result.Matches.Add(new MatchResult(e,m.Value));
            }
            if (Array.IndexOf(SheetIds, industry) >= 0) result.Sheet = industry;
            else if (industry == "auto") {
                int[] counts = Terms.Select(t => t.Count(p => Regex.IsMatch(text,p,Options))).ToArray();
                int max = counts.Max();
                if (max > 0 && counts.Count(n=>n==max)==1) result.Sheet = SheetIds[Array.IndexOf(counts,max)];
            }
            return result;
        }
        public static string Draft(string role, string company, List<MatchResult> matches) {
            string target = role.Trim() + (company.Trim().Length > 0 ? " bei " + company.Trim() : "");
            string proof = String.Join(" ",matches.Take(3).Select(m=>m.Evidence.Sentence));
            if (proof.Length == 0) proof = "Ich bringe über 25 Jahre kaufmännische Berufspraxis mit und habe mich zum KI-Manager (DEKRA) weitergebildet.";
            string nl = Environment.NewLine;
            return "Guten Tag,"+nl+nl+"Ihre Ausschreibung als "+target+" hat mein Interesse geweckt. Besonders interessiert mich, wie ich meine bisherigen Erfahrungen in Ihr Team einbringen kann."+nl+nl+proof+nl+nl+"Gerne erläutere ich Ihnen im persönlichen Gespräch, wie ich Sie in dieser Position unterstützen kann."+nl+nl+"Mit freundlichen Grüßen"+nl+"Sascha Brune";
        }
    }
    public static class CloudImport {
        private static string Field(Dictionary<string,object> d,string name,int max) {
            object obj;
            if(!d.TryGetValue(name,out obj) || !(obj is string))return "";
            string value=((string)obj).Trim();
            return value.Length>max?value.Substring(0,max):value;
        }
        public static bool PublicUrl(string value) {
            Uri uri;
            return Uri.TryCreate(value,UriKind.Absolute,out uri) &&
                (uri.Scheme=="http"||uri.Scheme=="https") &&
                !String.IsNullOrEmpty(uri.Host) && String.IsNullOrEmpty(uri.UserInfo) &&
                !uri.IsLoopback;
        }
        private static string CanonicalUrl(string value) {
            Uri uri;
            if(!Uri.TryCreate(value,UriKind.Absolute,out uri))return value.Trim();
            return uri.GetLeftPart(UriPartial.Path).TrimEnd('/')+uri.Query;
        }
        public static List<ApplicationRecord> Parse(string json) {
            if(json==null||json.Length>1000000)throw new InvalidDataException("Suchbericht ist zu groß.");
            var serializer=new JavaScriptSerializer{MaxJsonLength=1000000,RecursionLimit=20};
            var root=serializer.DeserializeObject(json) as Dictionary<string,object>;
            object version,jobs;
            if(root==null||!root.TryGetValue("version",out version)||!(version is int)||(int)version!=1||
                !root.TryGetValue("jobs",out jobs)||!(jobs is object[]))
                throw new InvalidDataException("Unbekanntes Format. Erwartet wird ein KI-Stellenbericht, Version 1.");
            var list=new List<ApplicationRecord>();
            foreach(object item in ((object[])jobs).Take(100)) {
                var job=item as Dictionary<string,object>;
                if(job==null)continue;
                string company=Field(job,"company",160),role=Field(job,"role",160),url=Field(job,"url",2000),
                    description=Field(job,"description",20000),location=Field(job,"location",500),
                    recommendation=Field(job,"recommendation",8000),sheet=Field(job,"sheet",40);
                if(company.Length==0||role.Length==0||description.Length==0||!PublicUrl(url))continue;
                string industry=Array.IndexOf(Agent.SheetIds,sheet)>=0?sheet:sheet=="none"?"none":"auto";
                var analysis=Agent.Analyze(role,description,industry);
                string subject=Field(job,"subject",500),draft=Field(job,"draft",20000);
                list.Add(new ApplicationRecord{Id=Guid.NewGuid().ToString("N"), Company=company,Role=role,
                    Description=description,Location=location,JobUrl=url,Recommendation=recommendation,
                    Industry=industry,Sheet=analysis.Sheet??"",Subject=subject.Length>0?subject:"Bewerbung als "+role,
                    Draft=draft.Length>0?draft:Agent.Draft(role,company,analysis.Matches),Status="Vorschlag",Updated=DateTime.Now});
            }
            return list;
        }
        public static List<ApplicationRecord> Merge(List<ApplicationRecord> existing,List<ApplicationRecord> incoming,out int added) {
            var next=new List<ApplicationRecord>(existing);added=0;
            foreach(var r in incoming) {
                if(next.Any(x=>(PublicUrl(x.JobUrl)&&String.Equals(CanonicalUrl(x.JobUrl),CanonicalUrl(r.JobUrl),StringComparison.OrdinalIgnoreCase))||
                    (String.Equals(x.Company,r.Company,StringComparison.OrdinalIgnoreCase)&&String.Equals(x.Role,r.Role,StringComparison.OrdinalIgnoreCase)&&
                    String.Equals(x.Location,r.Location,StringComparison.OrdinalIgnoreCase)))) continue;
                next.Add(r);added++;
            }
            return next;
        }
    }
    public static class RecordStore {
        public static string DirectoryPath { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"SaschaBrune","Bewerbungsdaten"); } }
        public static string FilePath { get { return Path.Combine(DirectoryPath,"bewerbungen.xml"); } }
        public static List<ApplicationRecord> Load(string path) {
            if (!File.Exists(path)) return new List<ApplicationRecord>();
            using(var stream=File.OpenRead(path)) {
                return (List<ApplicationRecord>)new XmlSerializer(typeof(List<ApplicationRecord>)).Deserialize(stream);
            }
        }
        public static void Save(string path,List<ApplicationRecord> records) {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string temp = path+"."+Guid.NewGuid().ToString("N")+".tmp";
            try {
                using(var stream=File.Create(temp)) new XmlSerializer(typeof(List<ApplicationRecord>)).Serialize(stream,records);
                if(File.Exists(path)) File.Replace(temp,path,null);
                else File.Move(temp,path);
            } finally { if(File.Exists(temp)) File.Delete(temp); }
        }
    }
    public class MainForm : Form {
        private readonly Color Navy = Color.FromArgb(11,32,38), Teal = Color.FromArgb(8,109,101), Mint=Color.FromArgb(185,244,216), Background=Color.FromArgb(247,246,241), Ink=Color.FromArgb(20,39,44), Muted=Color.FromArgb(82,102,107);
        private readonly string[] IndustryIds = {"auto","angebot","typenschild","beipackzettel","none"};
        private readonly string[] StatusValues={"Vorschlag","Entwurf","Beworben","Gespräch","Absage","Zusage","Zurückgezogen"};
        private TextBox company, role, description, subject, draft, evidenceText;
        private ComboBox industry, historyStatus;
        private Label resultStatus, sheetLabel, historyCount, savedLabel;
        private Button openPdf, savePdf, copyDraft, exportDraft, saveRecord, loadRecord, statusButton, deleteRecord;
        private TabControl tabs;
        private DataGridView grid, cloudGrid;
        private Label cloudCount,watchStatus;
        private TextBox cloudDetails;
        private Button cloudOpen,cloudLoad,stopWatch;
        private System.Windows.Forms.Timer watchTimer;
        private string watchFolder="";
        private readonly Dictionary<string,string> processedFiles=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
        private CheckBox checkedFacts, checkedDocuments, checkedQr;
        private List<ApplicationRecord> records = new List<ApplicationRecord>();
        private AnalysisResult current;
        private string currentId="", analyzedSignature="";
        private bool loading, storeWritable=true;
        public MainForm() {
            Text="Sascha Brune | Bewerbungsagent 2027 — KI-Stellensuche";
            StartPosition=FormStartPosition.CenterScreen;
            MinimumSize=new Size(850,640);
            Size=new Size(1190,850);
            Font=new Font("Segoe UI",10f);
            BackColor=Background;
            ForeColor=Ink;
            AutoScaleMode=AutoScaleMode.Dpi;
            string icon=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Bewerbungsagent.ico");
            if(File.Exists(icon)) try { Icon=new Icon(icon); } catch {}
            var shell=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=2,BackColor=Background};
            shell.RowStyles.Add(new RowStyle(SizeType.Absolute,84)); shell.RowStyles.Add(new RowStyle(SizeType.Percent,100));
            var header=new Panel{Dock=DockStyle.Fill,BackColor=Navy,Margin=new Padding(0)};
            var logo=new Label{Text="SB",Font=new Font("Segoe UI",17f,FontStyle.Bold),ForeColor=Mint,BackColor=Color.FromArgb(24,56,61),TextAlign=ContentAlignment.MiddleCenter,Bounds=new Rectangle(22,18,48,48)};
            var name=new Label{Text="Bewerbungsagent 2027",AutoSize=true,Font=new Font("Segoe UI",19f,FontStyle.Bold),ForeColor=Color.White,Location=new Point(84,13)};
            var tagline=new Label{Text="Sascha Brune  ·  KI-Stellensuche & Bewerbungszentrale",AutoSize=true,ForeColor=Mint,Location=new Point(86,49)};
            header.Controls.Add(logo); header.Controls.Add(name); header.Controls.Add(tagline);
            tabs=new TabControl{Dock=DockStyle.Fill,Padding=new Point(18,9),Margin=new Padding(16),Font=new Font("Segoe UI",10f,FontStyle.Bold)};
            tabs.TabPages.Add(BuildCloudPage()); tabs.TabPages.Add(BuildApplicationPage()); tabs.TabPages.Add(BuildHistoryPage()); tabs.TabPages.Add(BuildProfilePage());
            shell.Controls.Add(header,0,0);shell.Controls.Add(tabs,0,1);Controls.Add(shell);
            try { records=RecordStore.Load(RecordStore.FilePath); } catch(Exception ex) {
                storeWritable=false; MessageBox.Show(this,"Die vorhandene Bewerbungsdatei konnte nicht geladen werden. Sie wird nicht überschrieben.\n\n"+ex.Message,"Lokale Daten",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
            RefreshGrid();
            ClearAnalysis();
            StartSavedWatch();
        }
        private Label LabelText(string text, int size=10, bool bold=false) {
            return new Label{Text=text,AutoSize=true,Font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular),ForeColor=Ink,Margin=new Padding(0,0,0,6)};
        }
        private Label Note(string text) { var l=LabelText(text,9); l.ForeColor=Muted; l.MaximumSize=new Size(510,0); return l; }
        private Button ButtonText(string text,bool primary=false) {
            var b=new Button{Text=text,AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,MinimumSize=new Size(95,40),Padding=new Padding(9,4,9,4),Margin=new Padding(0,0,8,7),FlatStyle=FlatStyle.Flat,BackColor=primary?Teal:Color.White,ForeColor=primary?Color.White:Ink,Font=new Font("Segoe UI",10f,FontStyle.Bold),Cursor=Cursors.Hand};
            b.FlatAppearance.BorderColor=primary?Teal:Color.FromArgb(188,204,195);
            return b;
        }
        private TextBox Field(bool multiline=false,int height=0,bool readOnly=false) {
            return new TextBox{Dock=DockStyle.Top,Multiline=multiline,ScrollBars=multiline?ScrollBars.Vertical:ScrollBars.None,Font=new Font("Segoe UI",10.5f),ReadOnly=readOnly,BackColor=Color.White,ForeColor=Ink,Height=height>0?height:30,BorderStyle=BorderStyle.FixedSingle,Margin=new Padding(0,0,0,12),WordWrap=true};
        }
        private ComboBox Choice(string[] choices) {
            var c=new ComboBox{Dock=DockStyle.Top,DropDownStyle=ComboBoxStyle.DropDownList,Font=new Font("Segoe UI",10.5f),Margin=new Padding(0,0,0,12)};
            c.Items.AddRange(choices); c.SelectedIndex=0; return c;
        }
        private TableLayoutPanel Stack() {
            return new TableLayoutPanel{Dock=DockStyle.Top,AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,ColumnCount=1,RowCount=0,BackColor=Color.White,Padding=new Padding(21,18,21,18),GrowStyle=TableLayoutPanelGrowStyle.AddRows};
        }
        private void Add(TableLayoutPanel p,Control c) { int r=p.RowCount++;p.RowStyles.Add(new RowStyle(SizeType.AutoSize)); c.Anchor=AnchorStyles.Left|AnchorStyles.Right|AnchorStyles.Top; p.Controls.Add(c,0,r); }
        private FlowLayoutPanel Actions(params Button[] bs) { var f=new FlowLayoutPanel{AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,Dock=DockStyle.Top,WrapContents=true,FlowDirection=FlowDirection.LeftToRight,Margin=new Padding(0,4,0,7)}; f.Controls.AddRange(bs);return f; }
        private Panel ScrollPanel(TableLayoutPanel child) {
            var p=new Panel{Dock=DockStyle.Fill,AutoScroll=true,BackColor=Color.White,Margin=new Padding(7),BorderStyle=BorderStyle.FixedSingle};p.Controls.Add(child); return p;
        }
        private TabPage BuildCloudPage() {
            var page=new TabPage("KI-Stellensuche"){BackColor=Background,Padding=new Padding(23)};
            var layout=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=7};
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent,60));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent,40));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.Controls.Add(LabelText("KI-Stellensuche",20,true),0,0);
            layout.Controls.Add(Note("Die autonome Suche läuft täglich um 10 Uhr in ChatGPT, auch bei ausgeschaltetem PC. Lade den JSON-Suchbericht herunter und übernimm ihn hier. Keine automatische Bewerbung."),0,1);
            var import=ButtonText("Suchbericht importieren",true);
            import.Click+=(s,e)=>ImportFile();
            var chat=ButtonText("ChatGPT öffnen");chat.Click+=(s,e)=>OpenWeb("https://chatgpt.com/");
            var watch=ButtonText("Download-Ordner überwachen");watch.Click+=(s,e)=>ChooseWatch();
            stopWatch=ButtonText("Überwachung stoppen");stopWatch.Click+=(s,e)=>StopWatch();
            layout.Controls.Add(Actions(import,chat,watch,stopWatch),0,2);
            cloudGrid=new DataGridView{Dock=DockStyle.Fill,ReadOnly=true,AllowUserToAddRows=false,AllowUserToDeleteRows=false,AllowUserToResizeRows=false,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,SelectionMode=DataGridViewSelectionMode.FullRowSelect,MultiSelect=false,RowHeadersVisible=false,BackgroundColor=Color.White,BorderStyle=BorderStyle.FixedSingle,GridColor=Color.FromArgb(220,228,223),RowTemplate={Height=36},EnableHeadersVisualStyles=false};
            cloudGrid.ColumnHeadersDefaultCellStyle.BackColor=Navy;cloudGrid.ColumnHeadersDefaultCellStyle.ForeColor=Color.White;cloudGrid.ColumnHeadersDefaultCellStyle.Font=new Font("Segoe UI",10f,FontStyle.Bold);
            cloudGrid.DefaultCellStyle.SelectionBackColor=Mint;cloudGrid.DefaultCellStyle.SelectionForeColor=Ink;
            cloudGrid.Columns.Add("company","Unternehmen");cloudGrid.Columns.Add("role","Stelle");cloudGrid.Columns.Add("location","Ort / Arbeitsmodell");cloudGrid.Columns.Add("status","Status");
            cloudGrid.Columns[1].FillWeight=155;cloudGrid.Columns[2].FillWeight=95;cloudGrid.Columns[3].FillWeight=65;
            cloudGrid.SelectionChanged+=(s,e)=>RefreshCloudSelection();
            cloudGrid.CellDoubleClick+=(s,e)=>{if(e.RowIndex>=0)LoadRecord(CloudSelected());};
            layout.Controls.Add(cloudGrid,0,3);
            cloudDetails=Field(true,120,true);cloudDetails.Dock=DockStyle.Fill;cloudDetails.Margin=new Padding(0,10,0,6);layout.Controls.Add(cloudDetails,0,4);
            cloudOpen=ButtonText("Originalanzeige öffnen");cloudOpen.Click+=(s,e)=>{var r=CloudSelected();if(r!=null)OpenWeb(r.JobUrl);};
            cloudLoad=ButtonText("Bewerbung vorbereiten",true);cloudLoad.Click+=(s,e)=>LoadRecord(CloudSelected());
            layout.Controls.Add(Actions(cloudLoad,cloudOpen),0,5);
            var bottom=Stack();bottom.Padding=new Padding(0);cloudCount=Note("");watchStatus=Note("");Add(bottom,cloudCount);Add(bottom,watchStatus);layout.Controls.Add(bottom,0,6);
            page.Controls.Add(layout);return page;
        }
        private ApplicationRecord CloudSelected() {
            return cloudGrid==null||cloudGrid.SelectedRows.Count==0?null:cloudGrid.SelectedRows[0].Tag as ApplicationRecord;
        }
        private void RefreshCloud() {
            if(cloudGrid==null)return;cloudGrid.Rows.Clear();
            foreach(var r in records.Where(x=>CloudImport.PublicUrl(x.JobUrl)).OrderByDescending(x=>x.Updated)) {
                int i=cloudGrid.Rows.Add(r.Company,r.Role,r.Location,r.Status);cloudGrid.Rows[i].Tag=r;
            }
            if(cloudCount!=null)cloudCount.Text=cloudGrid.Rows.Count+" importierte Stellen · lokal gespeichert";
            RefreshCloudSelection();
        }
        private void RefreshCloudSelection() {
            if(cloudDetails==null||cloudOpen==null||cloudLoad==null)return;
            var r=CloudSelected();cloudOpen.Enabled=cloudLoad.Enabled=r!=null;
            cloudDetails.Text=r==null?"Noch keine Stelle ausgewählt. Importiere einen Suchbericht.":r.Recommendation+Environment.NewLine+Environment.NewLine+r.Description+Environment.NewLine+Environment.NewLine+"Quelle: "+r.JobUrl;
        }
        private void OpenWeb(string url) {
            if(!CloudImport.PublicUrl(url)){MessageBox.Show(this,"Der Link ist ungültig.","Originalanzeige");return;}
            try{Process.Start(new ProcessStartInfo(url){UseShellExecute=true});}catch(Exception ex){Error(ex);}
        }
        private void ImportFile() {
            if(!storeWritable){MessageBox.Show(this,"Der lokale Datenspeicher ist nicht verfügbar.");return;}
            using(var d=new OpenFileDialog{Title="KI-Suchbericht auswählen",Filter="KI-Stellenbericht (*.json)|*.json",CheckFileExists=true,Multiselect=false}) {
                string downloads=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),"Downloads");
                if(Directory.Exists(downloads))d.InitialDirectory=downloads;
                if(d.ShowDialog(this)!=DialogResult.OK)return;
                try{int added=ImportReport(d.FileName);MessageBox.Show(this,added+" neue Stellen übernommen. Bereits bekannte Stellen wurden nicht überschrieben.","Import abgeschlossen");}
                catch(Exception ex){Error(ex);}
            }
        }
        private int ImportReport(string path) {
            if(!storeWritable)throw new InvalidOperationException("Der lokale Datenspeicher ist nicht verfügbar.");
            var info=new FileInfo(path);
            if(info.Length>2000000)throw new InvalidDataException("Suchbericht ist zu groß (maximal 2 MB).");
            var incoming=CloudImport.Parse(File.ReadAllText(path,new UTF8Encoding(false,true)));
            int added;var next=CloudImport.Merge(records,incoming,out added);
            if(added>0){RecordStore.Save(RecordStore.FilePath,next);records=next;RefreshGrid();}
            if(cloudCount!=null)cloudCount.Text=cloudGrid.Rows.Count+" importierte Stellen · zuletzt "+added+" neu übernommen";
            return added;
        }
        private static string WatchSettings {get{return Path.Combine(RecordStore.DirectoryPath,"suchbericht-ordner.txt");}}
        private void ChooseWatch() {
            if(!storeWritable){MessageBox.Show(this,"Der lokale Datenspeicher ist nicht verfügbar.");return;}
            using(var dialog=new FolderBrowserDialog{Description="Ordner für heruntergeladene KI-Suchberichte wählen",ShowNewFolderButton=false}) {
                string downloads=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),"Downloads");
                if(Directory.Exists(downloads))dialog.SelectedPath=downloads;
                if(dialog.ShowDialog(this)!=DialogResult.OK)return;
                if(MessageBox.Show(this,"Nur Dateien namens Stellenangebote-Sascha-JJJJ-MM-TT.json in diesem Ordner werden während geöffneter App automatisch gelesen. Andere Dateien bleiben unberührt. Überwachung aktivieren?","Ordner überwachen",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;
                try{Directory.CreateDirectory(RecordStore.DirectoryPath);File.WriteAllText(WatchSettings,dialog.SelectedPath);EnableWatch(dialog.SelectedPath);}catch(Exception ex){Error(ex);}
            }
        }
        private void StartSavedWatch() {
            try{if(storeWritable&&File.Exists(WatchSettings)){string folder=File.ReadAllText(WatchSettings).Trim();if(Directory.Exists(folder)){EnableWatch(folder);return;}}}catch{}
            stopWatch.Enabled=false;watchStatus.Text="Ordnerüberwachung aus.";
        }
        private void EnableWatch(string folder) {
            watchFolder=folder;processedFiles.Clear();stopWatch.Enabled=true;
            if(watchTimer==null){watchTimer=new System.Windows.Forms.Timer{Interval=30000};watchTimer.Tick+=(s,e)=>ScanWatch();}
            watchTimer.Start();ScanWatch();
        }
        private void StopWatch() {
            try{if(File.Exists(WatchSettings))File.Delete(WatchSettings);if(watchTimer!=null)watchTimer.Stop();watchFolder="";stopWatch.Enabled=false;watchStatus.Text="Ordnerüberwachung aus.";}catch(Exception ex){Error(ex);}
        }
        private void ScanWatch() {
            if(String.IsNullOrEmpty(watchFolder)||!Directory.Exists(watchFolder)){watchStatus.Text="Überwachter Ordner nicht erreichbar.";return;}
            int added=0,errors=0;
            try {
                foreach(string file in Directory.EnumerateFiles(watchFolder,"Stellenangebote-Sascha-*.json",SearchOption.TopDirectoryOnly).Where(x=>Regex.IsMatch(Path.GetFileName(x),@"^Stellenangebote-Sascha-\d{4}-\d{2}-\d{2}(?: \(\d+\))?\.json$",RegexOptions.IgnoreCase)).OrderByDescending(x=>File.GetLastWriteTimeUtc(x)).Take(60)) {
                    var info=new FileInfo(file);string key=info.LastWriteTimeUtc.Ticks+":"+info.Length;
                    string seen;if(processedFiles.TryGetValue(file,out seen)&&seen==key)continue;
                    try{added+=ImportReport(file);processedFiles[file]=key;}catch{errors++;}
                }
                watchStatus.Text="Ordnerüberwachung aktiv · "+added+" neue Stellen · "+(errors==0?"keine Importfehler":errors+" Datei(en) noch nicht lesbar")+" · "+DateTime.Now.ToString("HH:mm");
            }catch(Exception ex){watchStatus.Text="Ordnerüberwachung: "+ex.Message;}
        }
        private TabPage BuildApplicationPage() {
            var page=new TabPage("Bewerbung vorbereiten"){BackColor=Background,Padding=new Padding(11)};
            var columns=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=1,BackColor=Background};
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,43));columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,57));
            columns.RowStyles.Add(new RowStyle(SizeType.Percent,100));
            var left=Stack();
            Add(left,LabelText("Stellenanzeige",16,true));Add(left,Note("Füge die Anzeige ein, wähle die Branche und prüfe deine Anknüpfungspunkte."));
            company=Field();company.MaxLength=160;Add(left,LabelText("Unternehmen (optional)",10,true));Add(left,company);
            role=Field();role.MaxLength=160;Add(left,LabelText("Stellenbezeichnung",10,true));Add(left,role);
            industry=Choice(new[]{"Automatisch nach Branchenbegriffen","Software & IT","Industrie & Mittelstand","Pharma & Gesundheit","Kein Eyecatcher"});
            Add(left,LabelText("Branche",10,true));Add(left,industry);
            description=Field(true,225);description.MaxLength=20000;Add(left,LabelText("Anzeigentext",10,true));Add(left,description);
            var analyze=ButtonText("Anzeige prüfen",true); var reset=ButtonText("Neue Bewerbung");
            analyze.Click+=(s,e)=>AnalyzeCurrent();reset.Click+=(s,e)=>ResetForm(true);Add(left,Actions(analyze,reset));
            Add(left,Note("Lokale regelbasierte Schlüsselwortanalyse. Autonome KI-Suchergebnisse können im ersten Reiter übernommen werden. Originalnachweise und Stellenausschreibung selbst prüfen."));
            var right=Stack();
            Add(right,LabelText("Auswertung & Entwurf",16,true));resultStatus=Note("");Add(right,resultStatus);
            sheetLabel=LabelText("",12,true);Add(right,sheetLabel);openPdf=ButtonText("PDF ansehen");savePdf=ButtonText("PDF speichern");openPdf.Click+=(s,e)=>OpenPdf();savePdf.Click+=(s,e)=>SavePdf();Add(right,Actions(openPdf,savePdf));
            Add(right,LabelText("Erkannte Erfahrungen",10,true));evidenceText=Field(true,145,true);Add(right,evidenceText);
            Add(right,LabelText("Betreff",10,true));subject=Field();Add(right,subject);
            Add(right,LabelText("E-Mail-Entwurf (bearbeitbar)",10,true));draft=Field(true,160);Add(right,draft);
            copyDraft=ButtonText("Kopieren");exportDraft=ButtonText("Text exportieren");saveRecord=ButtonText("Lokal in Übersicht speichern",true);
            copyDraft.Click+=(s,e)=>CopyDraft();exportDraft.Click+=(s,e)=>ExportDraft();saveRecord.Click+=(s,e)=>SaveCurrent();
            Add(right,Actions(copyDraft,exportDraft,saveRecord));
            savedLabel=Note("");Add(right,savedLabel);
            Add(right,LabelText("Vor dem Versand",10,true));
            checkedFacts=new CheckBox{Text="Firma, Stelle und Angaben geprüft",AutoSize=true};
            checkedDocuments=new CheckBox{Text="Lebenslauf und Originalzeugnisse beigefügt",AutoSize=true};
            checkedQr=new CheckBox{Text="Eyecatcher und QR-Code geprüft",AutoSize=true};
            Add(right,checkedFacts);Add(right,checkedDocuments);Add(right,checkedQr);
            Add(right,Note("Es wird nichts automatisch versendet. Gespeicherte Anzeigen und Entwürfe bleiben unverschlüsselt im Windows-Benutzerkonto."));
            company.TextChanged+=InputChanged;role.TextChanged+=InputChanged;description.TextChanged+=InputChanged;industry.SelectedIndexChanged+=InputChanged;
            columns.Controls.Add(ScrollPanel(left),0,0);columns.Controls.Add(ScrollPanel(right),1,0);page.Controls.Add(columns);return page;
        }
        private TabPage BuildHistoryPage() {
            var page=new TabPage("Bewerbungsübersicht"){BackColor=Background,Padding=new Padding(24)};
            var layout=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=5};
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.Controls.Add(LabelText("Deine Bewerbungen",18,true),0,0);
            historyCount=Note("");layout.Controls.Add(historyCount,0,1);
            grid=new DataGridView{Dock=DockStyle.Fill,ReadOnly=true,AllowUserToAddRows=false,AllowUserToDeleteRows=false,AllowUserToResizeRows=false,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,SelectionMode=DataGridViewSelectionMode.FullRowSelect,MultiSelect=false,RowHeadersVisible=false,BackgroundColor=Color.White,BorderStyle=BorderStyle.FixedSingle,GridColor=Color.FromArgb(220,228,223),RowTemplate={Height=36},EnableHeadersVisualStyles=false};
            grid.ColumnHeadersDefaultCellStyle.BackColor=Navy;grid.ColumnHeadersDefaultCellStyle.ForeColor=Color.White;grid.ColumnHeadersDefaultCellStyle.Font=new Font("Segoe UI",10f,FontStyle.Bold);
            grid.DefaultCellStyle.SelectionBackColor=Mint;grid.DefaultCellStyle.SelectionForeColor=Ink;
            grid.Columns.Add("date","Geändert");grid.Columns.Add("company","Unternehmen");grid.Columns.Add("role","Stelle");grid.Columns.Add("status","Status");
            grid.Columns[0].FillWeight=65;grid.Columns[1].FillWeight=100;grid.Columns[2].FillWeight=140;grid.Columns[3].FillWeight=80;
            grid.SelectionChanged+=(s,e)=>SyncHistorySelection();grid.CellDoubleClick+=(s,e)=>{if(e.RowIndex>=0)LoadSelected();};layout.Controls.Add(grid,0,2);
            var row=new FlowLayoutPanel{AutoSize=true,Dock=DockStyle.Top,Padding=new Padding(0,12,0,0),WrapContents=true};
            loadRecord=ButtonText("Entwurf öffnen",true);loadRecord.Click+=(s,e)=>LoadSelected();
            historyStatus=Choice(StatusValues);historyStatus.Width=155;historyStatus.Dock=DockStyle.None;historyStatus.Margin=new Padding(0,7,10,7);
            statusButton=ButtonText("Status speichern");statusButton.Click+=(s,e)=>UpdateStatus();
            deleteRecord=ButtonText("Eintrag löschen");deleteRecord.Click+=(s,e)=>DeleteSelected();
            row.Controls.Add(loadRecord);row.Controls.Add(historyStatus);row.Controls.Add(statusButton);row.Controls.Add(deleteRecord);layout.Controls.Add(row,0,3);
            layout.Controls.Add(Note("Die Übersicht wird nur auf diesem PC gespeichert. Keine automatische Übermittlung und kein automatisches Status-Tracking."),0,4);
            page.Controls.Add(layout);return page;
        }
        private TabPage BuildProfilePage() {
            var page=new TabPage("Profil & PDF-Vorlagen"){BackColor=Background,Padding=new Padding(24)};
            var p=Stack();Add(p,LabelText("Sascha Brune — Bewerbungsprofil",19,true));
            Add(p,Note("KI-Manager (DEKRA) · langjährige Berufspraxis in Systemeinführung, Vertrieb, Kundenbetreuung und ERP."));
            var profile=ButtonText("Interaktives Profil öffnen",true);profile.Click+=(s,e)=>OpenFile(Path.Combine("profilseite","index.html"));Add(p,Actions(profile));
            for(int i=0;i<Agent.SheetNames.Length;i++) {
                int n=i; Add(p,LabelText(Agent.SheetNames[n],12,true));
                var open=ButtonText("PDF öffnen");var save=ButtonText("PDF speichern");
                open.Click+=(s,e)=>OpenFile(Path.Combine("pdf",Agent.PdfNames[n]));save.Click+=(s,e)=>ExportPdf(n);
                Add(p,Actions(open,save));
            }
            Add(p,Note("Die bestehenden PDF-Blätter wurden unverändert übernommen. Vor Weitergabe die Angaben und die bisherigen QR-Zieladressen prüfen."));
            var folder=ButtonText("Lokalen Datenordner öffnen");folder.Click+=(s,e)=>{try { Directory.CreateDirectory(RecordStore.DirectoryPath);Process.Start(RecordStore.DirectoryPath); } catch(Exception ex){Error(ex);}};Add(p,Actions(folder));
            Add(p,Note("Die Desktop-App verwaltet lokale Daten; die KI-Suche läuft getrennt in ChatGPT. Kein API-Schlüssel und kein automatischer Versand. Das interaktive Profil öffnet sich im Standardbrowser."));
            page.Controls.Add(ScrollPanel(p));return page;
        }
        private string Signature() { return company.Text+"\u001f"+role.Text+"\u001f"+description.Text+"\u001f"+industry.SelectedIndex; }
        private void InputChanged(object s,EventArgs e) {
            if(loading || current==null) return;
            if(Signature()!=analyzedSignature) {
                resultStatus.Text="Eingaben geändert. Bitte Anzeige erneut prüfen, bevor du den Entwurf speicherst.";
                openPdf.Enabled=savePdf.Enabled=copyDraft.Enabled=exportDraft.Enabled=saveRecord.Enabled=false;
            } else SetActions();
        }
        private void ClearAnalysis() {
            current=null;analyzedSignature="";resultStatus.Text="Noch keine Anzeige ausgewertet.";sheetLabel.Text="Bewerbungsblatt: —";evidenceText.Clear();subject.Clear();draft.Clear();savedLabel.Text="";
            checkedFacts.Checked=checkedDocuments.Checked=checkedQr.Checked=false;SetActions();
        }
        private void SetActions() {
            bool valid=current!=null && Signature()==analyzedSignature;
            openPdf.Enabled=savePdf.Enabled=valid && current.Sheet!=null;copyDraft.Enabled=exportDraft.Enabled=valid;saveRecord.Enabled=valid && storeWritable;
        }
        private void ResetForm(bool ask) {
            if(ask && (role.Text.Length>0 || draft.Text.Length>0) && MessageBox.Show(this,"Eine neue Bewerbung beginnen? Nicht gespeicherte Änderungen gehen verloren.","Neue Bewerbung",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes) return;
            loading=true;currentId="";company.Clear();role.Clear();description.Clear();industry.SelectedIndex=0;ClearAnalysis();loading=false;company.Focus();
        }
        private void AnalyzeCurrent() {
            if(String.IsNullOrWhiteSpace(role.Text)||String.IsNullOrWhiteSpace(description.Text)) {MessageBox.Show(this,"Bitte Stellenbezeichnung und Anzeigentext eingeben.","Eingaben fehlen");return;}
            if(current!=null && draft.Text.Length>0 && MessageBox.Show(this,"Die erneute Auswertung ersetzt den bisherigen E-Mail-Entwurf. Fortfahren?","Anzeige neu prüfen",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes) return;
            current=Agent.Analyze(role.Text,description.Text,IndustryIds[industry.SelectedIndex]);analyzedSignature=Signature();RenderResult(current);
            subject.Text="Bewerbung als "+role.Text.Trim();draft.Text=Agent.Draft(role.Text,company.Text,current.Matches);savedLabel.Text="";
            checkedFacts.Checked=checkedDocuments.Checked=checkedQr.Checked=false;SetActions();
        }
        private void RenderResult(AnalysisResult result) {
            resultStatus.Text=result.Matches.Count==0?"Keine eindeutigen Schlüsselwörter erkannt. Anforderungen selbst abgleichen.":result.Matches.Count+" thematische Anknüpfungspunkte erkannt (keine Eignungsbewertung).";
            int index=Array.IndexOf(Agent.SheetIds,result.Sheet);sheetLabel.Text=index<0?"Kein eindeutiges Bewerbungsblatt — ggf. Branche manuell wählen.":Agent.SheetNames[index];
            if(industry.SelectedIndex==4) sheetLabel.Text="Kein Eyecatcher ausgewählt.";
            evidenceText.Text=String.Join(Environment.NewLine+Environment.NewLine,result.Matches.Select(m=>m.Evidence.Title+Environment.NewLine+m.Evidence.Text+Environment.NewLine+"Begriff: "+m.Keyword+"  |  Beleg: "+m.Evidence.Source));
        }
        private void OpenFile(string asset) {
            try { string p=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Assets",asset);if(!File.Exists(p))throw new FileNotFoundException("Datei fehlt.",p);Process.Start(new ProcessStartInfo(p){UseShellExecute=true}); }catch(Exception ex){Error(ex);}
        }
        private void OpenPdf() { int index=Array.IndexOf(Agent.SheetIds,current==null?null:current.Sheet);if(index>=0)OpenFile(Path.Combine("pdf",Agent.PdfNames[index])); }
        private void SavePdf() { int index=Array.IndexOf(Agent.SheetIds,current==null?null:current.Sheet);if(index>=0)ExportPdf(index); }
        private void ExportPdf(int index) {
            using(var d=new SaveFileDialog{FileName=Agent.PdfNames[index],Filter="PDF-Dokument (*.pdf)|*.pdf",DefaultExt="pdf",AddExtension=true,OverwritePrompt=true}) if(d.ShowDialog(this)==DialogResult.OK)try{File.Copy(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Assets","pdf",Agent.PdfNames[index]),d.FileName,true);savedLabel.Text="PDF gespeichert.";}catch(Exception ex){Error(ex);}
        }
        private void CopyDraft() { try{Clipboard.SetText(subject.Text+Environment.NewLine+Environment.NewLine+draft.Text);savedLabel.Text="Betreff und Nachricht kopiert.";}catch(Exception ex){Error(ex);} }
        private void ExportDraft() {
            using(var d=new SaveFileDialog{FileName="Bewerbungsentwurf.txt",Filter="Textdatei (*.txt)|*.txt",DefaultExt="txt",AddExtension=true,OverwritePrompt=true})if(d.ShowDialog(this)==DialogResult.OK)try{File.WriteAllText(d.FileName,subject.Text+Environment.NewLine+Environment.NewLine+draft.Text,new UTF8Encoding(true));savedLabel.Text="Entwurf exportiert.";}catch(Exception ex){Error(ex);}
        }
        private ApplicationRecord Selected() { if(grid==null||grid.SelectedRows.Count==0)return null;return grid.SelectedRows[0].Tag as ApplicationRecord; }
        private void RefreshGrid() {
            if(grid==null)return;grid.Rows.Clear();
            foreach(var r in records.OrderByDescending(x=>x.Updated)) { int i=grid.Rows.Add(r.Updated.ToString("dd.MM.yyyy"),r.Company,r.Role,r.Status);grid.Rows[i].Tag=r; }
            historyCount.Text=records.Count+" lokal gespeicherte Bewerbungen";SyncHistorySelection();RefreshCloud();
        }
        private void SyncHistorySelection() {
            if(loadRecord==null || statusButton==null || deleteRecord==null || historyStatus==null)return;
            var r=Selected();loadRecord.Enabled=r!=null;statusButton.Enabled=deleteRecord.Enabled=r!=null&&storeWritable;historyStatus.Enabled=r!=null;
            if(r!=null){int i=Array.IndexOf(StatusValues,r.Status);historyStatus.SelectedIndex=i>=0?i:0;}
        }
        private void SaveCurrent() {
            if(!storeWritable || current==null || Signature()!=analyzedSignature)return;
            try {
                var existing=records.FirstOrDefault(x=>x.Id==currentId);
                var r=new ApplicationRecord{Id=existing==null?Guid.NewGuid().ToString("N"):existing.Id,Company=company.Text,Role=role.Text,Description=description.Text,Industry=IndustryIds[industry.SelectedIndex],Sheet=current.Sheet??"",Subject=subject.Text,Draft=draft.Text,Status=existing==null?"Entwurf":existing.Status,JobUrl=existing==null?"":existing.JobUrl,Location=existing==null?"":existing.Location,Recommendation=existing==null?"":existing.Recommendation,Updated=DateTime.Now};
                var next=records.Where(x=>x.Id!=r.Id).ToList();next.Add(r);RecordStore.Save(RecordStore.FilePath,next);records=next;currentId=r.Id;RefreshGrid();savedLabel.Text="Bewerbung lokal gespeichert.";
            }catch(Exception ex){Error(ex);}
        }
        private void LoadSelected() {LoadRecord(Selected());}
        private void LoadRecord(ApplicationRecord r) {
            if(r==null)return;
            if((role.Text.Length>0||draft.Text.Length>0)&&MessageBox.Show(this,"Diesen Entwurf öffnen? Nicht gespeicherte Änderungen gehen verloren.","Entwurf öffnen",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;
            loading=true;company.Text=r.Company;role.Text=r.Role;description.Text=r.Description;
            int idx=Array.IndexOf(IndustryIds,r.Industry);industry.SelectedIndex=idx<0?0:idx;
            current=Agent.Analyze(r.Role,r.Description,IndustryIds[industry.SelectedIndex]);current.Sheet=Array.IndexOf(Agent.SheetIds,r.Sheet)>=0?r.Sheet:null;
            currentId=r.Id;analyzedSignature=Signature();RenderResult(current);subject.Text=r.Subject;draft.Text=r.Draft;checkedFacts.Checked=checkedDocuments.Checked=checkedQr.Checked=false;savedLabel.Text="Gespeicherter Entwurf geöffnet.";loading=false;SetActions();tabs.SelectedIndex=1;
        }
        private void UpdateStatus() {
            var r=Selected();if(r==null||!storeWritable)return;string old=r.Status;DateTime date=r.Updated;
            try{r.Status=historyStatus.SelectedItem.ToString();r.Updated=DateTime.Now;RecordStore.Save(RecordStore.FilePath,records);RefreshGrid();}
            catch(Exception ex){r.Status=old;r.Updated=date;Error(ex);}
        }
        private void DeleteSelected() {
            var r=Selected();if(r==null||!storeWritable)return;
            if(MessageBox.Show(this,"Diesen lokalen Bewerbungseintrag endgültig löschen?","Eintrag löschen",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)!=DialogResult.Yes)return;
            try{var next=records.Where(x=>x.Id!=r.Id).ToList();RecordStore.Save(RecordStore.FilePath,next);records=next;if(currentId==r.Id)currentId="";RefreshGrid();}
            catch(Exception ex){Error(ex);}
        }
        protected override void OnFormClosed(FormClosedEventArgs e){if(watchTimer!=null)watchTimer.Dispose();base.OnFormClosed(e);}
        private void Error(Exception ex){MessageBox.Show(this,ex.Message,"Bewerbungsagent",MessageBoxButtons.OK,MessageBoxIcon.Warning);}
    }
    static class Program {
        private static void Assert(bool b,string message){if(!b)throw new Exception(message);}
        private static int SelfTest() {
            string path=Path.Combine(Path.GetTempPath(),"SB-test-"+Guid.NewGuid().ToString("N"),"data.xml");
            try {
                var a=Agent.Analyze("Customer Success Manager","Softwareanbieter, ERP, CRM, Schulung, KI","auto");
                Assert(a.Sheet=="angebot","IT");Assert(a.Matches.Count>=4,"Kompetenzen");
                Assert(Agent.Analyze("Pharma","Apotheke und Medizin","auto").Sheet=="beipackzettel","Pharma");
                Assert(Agent.Analyze("Maschinenbau","Industrie","auto").Sheet=="typenschild","Industrie");
                Assert(Agent.Analyze("IT","Software Pharma","auto").Sheet==null,"unklar");
                Assert(Agent.Analyze("Industrie","Maschinenbau","none").Sheet==null,"manuell kein Blatt");
                Assert(Agent.Analyze("Industrie","Maschinenbau","angebot").Sheet=="angebot","manuelle Branche");
                var d=Agent.Draft("Customer Success","Beispielfirma",a.Matches);Assert(d.Contains("Beispielfirma")&&!d.Contains("SAP"),"Entwurf");
                var list=new List<ApplicationRecord>{new ApplicationRecord{Id="1",Company="Test",Role="KI",Draft="äöü",Status="Entwurf"}};
                var cloud=CloudImport.Parse("{\"version\":1,\"jobs\":[{\"company\":\"Beispielfirma\",\"role\":\"KI-Koordinator\",\"location\":\"Bielefeld\",\"url\":\"https://example.org/stelle\",\"description\":\"KI Einführung\",\"subject\":\"Meine Bewerbung\",\"draft\":\"Guten Tag\",\"sheet\":\"angebot\",\"recommendation\":\"Beispiel\"},{\"company\":\"X\",\"role\":\"Test\",\"url\":\"file:///C:/test\",\"description\":\"Test\"}]}");
                Assert(cloud.Count==1&&cloud[0].Status=="Vorschlag"&&cloud[0].Draft=="Guten Tag"&&cloud[0].JobUrl=="https://example.org/stelle","KI-Import");
                int imported;var merged=CloudImport.Merge(list,cloud,out imported);Assert(imported==1&&merged.Count==2,"Import Speicherung");
                merged[1].Status="Beworben";var duplicate=CloudImport.Merge(merged,cloud,out imported);Assert(imported==0&&duplicate[1].Status=="Beworben","Duplikate/Status");
                Assert(!CloudImport.PublicUrl("javascript:alert(1)")&&!CloudImport.PublicUrl("http://localhost/"),"URL-Schutz");
                RecordStore.Save(path,list);Assert(RecordStore.Load(path)[0].Draft=="äöü","Speichern");list[0].Status="Beworben";RecordStore.Save(path,list);Assert(RecordStore.Load(path)[0].Status=="Beworben","Aktualisieren");
                return 0;
            } catch {return 1;} finally {try{if(Directory.Exists(Path.GetDirectoryName(path)))Directory.Delete(Path.GetDirectoryName(path),true);}catch{}}
        }
        [STAThread] static int Main(string[] args) {
            if(args.Length>0&&args[0]=="--selftest")return SelfTest();
            Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());return 0;
        }
    }
}
