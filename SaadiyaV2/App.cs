using System;
using System.IO;
using System.Globalization;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Threading;
using System.Reflection;
using Microsoft.Win32;
namespace Saadiya {
partial class Studio {
 Window w; string root,media="",source; Message[] variants;
 List<Job> jobs=new List<Job>();bool busy;
 T Get<T>(string n) where T:class{return (T)w.FindName(n);}
 TextBox Box(string n){return Get<TextBox>(n);}
 TextBlock Label(string n){return Get<TextBlock>(n);}
 Button Btn(string n){return Get<Button>(n);}
 bool fb{get{return Get<RadioButton>("FB").IsChecked==true;}}
 Job current{get{return Get<DataGrid>("Table").SelectedItem as Job;}}
 void Say(string s){Label("Status").Text=s;}
 bool Ask(string s){return MessageBox.Show(w,s,"Saadiya",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)==MessageBoxResult.Yes;}
 void Try(Action action){try{action();}catch(Exception ex){Say("Opération interrompue. "+(ex is IOException||ex is InvalidDataException?ex.Message:"Vérifiez le format et les droits d’accès."));}}
 void Bind(string key,Action a){Btn(key).Click+=delegate{Try(a);};}
 [STAThread] static void Main(string[] args){
    if(args.Contains("--witness")){Thread.Sleep(400);Environment.ExitCode=7;return;}
    bool test=args.Contains("--test");
    string dir=test?Path.Combine(Environment.CurrentDirectory,"trial-"+Guid.NewGuid().ToString("N")):Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"SaadiyaV2","Missions");
    using(var m=new Mutex(false,@"Local\SaadiyaV2"+(test?Guid.NewGuid().ToString("N"):""))){
      try{if(!m.WaitOne(0)){MessageBox.Show("Saadiya est déjà ouvert.");return;}}catch(AbandonedMutexException){}
      try{
        Directory.CreateDirectory(dir);var app=new Application();var ui=new Studio(dir);
        if(test){ui.Check();return;}
        var timer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(2)};timer.Tick+=delegate{ui.Tick();};timer.Start();app.Run(ui.w);
      }catch(Exception e){if(test)File.WriteAllText(Path.Combine(dir,"failure.txt"),e.ToString());else MessageBox.Show(e.Message);Environment.ExitCode=1;}
      finally{m.ReleaseMutex();}
    }
 }
 Studio(string dir){
    root=dir;
    using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("Window.xaml"))w=(Window)XamlReader.Load(stream);
    Bind("New",()=>Page(0));Bind("Queue",()=>Page(1));Bind("Tools",()=>Page(2));
    foreach(var k in new[]{"FB","WA"})Get<RadioButton>(k).Checked+=delegate{Box("Targets").Clear();ClearVariants();SetMedia("");Preview();};
    foreach(var k in new[]{"Body","Targets"})Box(k).TextChanged+=delegate{Preview();};
    Bind("Media",()=>Pick(fb?"Images|*.png;*.jpg;*.jpeg;*.webp":"Pièces|*.jpg;*.png;*.jpeg;*.webp;*.mp4;*.pdf",p=>SetMedia(Core.Media(p,fb))));
    Bind("ClearMedia",()=>SetMedia(""));
    Bind("ImportText",()=>Pick("JSON|*.json",Import));
    Bind("ImportTargets",()=>Pick("JSON|*.json",Targets));
    Get<ComboBox>("Variants").SelectionChanged+=delegate{Try(Choose);};
    Get<CheckBox>("Later").Click+=delegate{Timing();};
    Bind("Reset",()=>{if(Ask("Vider le formulaire ?"))Reset();});
    Bind("Create",Create);
    Get<DataGrid>("Table").SelectionChanged+=delegate{Review();};
    Bind("Go",Open);
    Bind("Copy",()=>{Clipboard.SetText(current.Text);Say("Texte copié.");});
    Bind("Folder",()=>Process.Start(new ProcessStartInfo(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),"explorer.exe"),"\""+Lot(current)+"\""){UseShellExecute=false}));
    Bind("Done",()=>{if(Ask("Confirmer que vous avez traité cette destination ?\n"+current.Current[0]))Change(Core.Advance);});
    Bind("Pause",()=>Change(j=>j.state=j.state=="En pause"?"Planifiée":"En pause"));
    Bind("Cancel",()=>{if(Ask("Annuler le suivi ? Les fichiers déjà créés seront conservés."))Change(j=>j.state="Annulée");});
    Bind("Clone",()=>{var j=current;if(Box("Body").Text!=""&&!Ask("Remplacer le formulaire en cours ?"))return;Reset();Get<RadioButton>(j.Facebook?"FB":"WA").IsChecked=true;Box("TitleBox").Text=j.title;Box("Body").Text=j.body;Box("Targets").Text=String.Join("\r\n",j.targets);SetMedia(j.file);Page(0);});
    InitBots();Reset();int errors=0;
    foreach(var d in Directory.GetDirectories(root)){try{jobs.Add(Core.Restore(d));}catch{errors++;}}
    jobs=jobs.OrderByDescending(j=>j.due).ToList();Refresh(null);Page(jobs.Count>0?1:0);
    if(errors>0)Say(errors+" dossier(s) illisible(s), conservés sur disque.");
    w.Closing+=(s,e)=>{if(busy){e.Cancel=true;Say("Attendre la fin de la préparation.");}else if(active.Count>0&&!Ask("Les robots lancés peuvent continuer. Quitter leur suivi ?"))e.Cancel=true;};
 }
 void Page(int i){
    var keys=new[]{"Edit","Jobs","Inventory"};
    for(int k=0;k<3;k++)Get<FrameworkElement>(keys[k]).Visibility=k==i?Visibility.Visible:Visibility.Collapsed;
    Label("Head").Text=new[]{"Nouvelle mission","Mes missions","Robots V1"}[i];
    Say(new[]{"Lecture seule des sources V1. Les doublons de destination sont regroupés.","Le compteur suit les confirmations manuelles de l’opérateur.","Détection locale. Aucune installation automatique."}[i]);
    if(i==1)Review();if(i==2)Scan();
 }
 void Pick(string filter,Action<string> f){var d=new OpenFileDialog{Filter=filter};if(d.ShowDialog(w)==true)f(d.FileName);}
 void SetMedia(string p){media=p??"";Label("MediaName").Text=media==""?"Aucun fichier":Path.GetFileName(media);Label("MediaName").ToolTip=media;}
 void ClearVariants(){variants=null;var c=Get<ComboBox>("Variants");c.Items.Clear();c.Visibility=Visibility.Collapsed;}
 void Import(string p){
    var doc=fb?Core.Read<FileV1>(p):null;
    var a=fb?doc.posts:Core.Read<Message[]>(p);
    if(a==null||a.Length<1||a.Length>1000||a.Any(x=>x==null||String.IsNullOrWhiteSpace(x.text)||x.text.Length>8000))throw new InvalidDataException("Textes absents ou invalides.");
    if(a.Any(x=>new[]{x.image,x.pdf,x.video}.Count(v=>!String.IsNullOrWhiteSpace(v))>1))throw new InvalidDataException("Plusieurs pièces par texte. Import refusé pour éviter une perte.");
    var groups=fb&&doc.groups!=null?Core.ReadGroups(p):null;
    ClearVariants();source=Path.GetDirectoryName(p);variants=a;
    var c=Get<ComboBox>("Variants");foreach(var x in a)c.Items.Add("Texte "+(c.Items.Count+1)+" sur "+a.Length);
    c.Visibility=a.Length>1?Visibility.Visible:Visibility.Collapsed;c.SelectedIndex=0;
    if(groups!=null)Box("Targets").Text=String.Join("\r\n",groups);
    Say("Import effectué. Vérifiez la pièce et les destinations.");
 }
 void Choose(){
    var i=Get<ComboBox>("Variants").SelectedIndex;if(i<0||variants==null)return;
    var m=variants[i];Box("Body").Text=m.text;
    string path=new[]{m.image,m.pdf,m.video}.FirstOrDefault(x=>!String.IsNullOrWhiteSpace(x));
    SetMedia(path==null?"":Path.Combine(source,path));
 }
 void Targets(string p){
    var rows=fb?Core.ReadGroups(p):Core.Read<Contact[]>(p).Select(x=>x.name+"|"+x.phone).ToArray();
    Box("Targets").Text=String.Join("\r\n",Core.Targets(fb,String.Join("\n",rows)));
 }
 void Preview(){
    Label("TargetLabel").Text=fb?"Groupes Facebook":"Contacts WhatsApp";
    Label("Format").Text=fb?"Un lien https://www.facebook.com/groups/… par ligne.":"Prénom | +numéro international par ligne. Variable : {name}";
    Label("FileHint").Text=(fb?"Image":"Image, PDF ou MP4")+"   •   100 Mo maximum";
    Label("Dest").Text=fb?"Groupe Facebook":"Contact WhatsApp";
    Label("Sample").Text=Box("Body").Text==""?"Votre texte apparaîtra ici.":Box("Body").Text;
    try{
      var list=Core.Targets(fb,Box("Targets").Text);var first=list[0].Split('|')[0];
      Label("Dest").Text=first;if(!fb)Label("Sample").Text=Label("Sample").Text.Replace("{name}",first);
      Label("Info").Text=list.Length+" destination(s) unique(s)   •   "+Box("Body").Text.Length+" caractères";
    }catch(Exception e){Label("Info").Text=e.Message;}
 }
 void Timing(){bool later=Get<CheckBox>("Later").IsChecked==true;Get<StackPanel>("Clock").Visibility=later?Visibility.Visible:Visibility.Collapsed;Btn("Create").Content=later?"Planifier le lot":"Préparer le lot";}
 void Reset(){
    ClearVariants();SetMedia("");foreach(var k in new[]{"Body","Targets","TitleBox"})Box(k).Clear();
    var next=DateTime.Now.AddMinutes(15);Get<DatePicker>("Day").SelectedDate=next.Date;Box("Hour").Text=next.ToString("HH':'mm");
    Get<CheckBox>("Later").IsChecked=false;Timing();Preview();
 }
 void Create(){
    DateTime utc=DateTime.UtcNow;
    if(Get<CheckBox>("Later").IsChecked==true){
       var date=Get<DatePicker>("Day").SelectedDate;DateTime time;
       if(!date.HasValue||!DateTime.TryParseExact(Box("Hour").Text,"HH:mm",CultureInfo.InvariantCulture,DateTimeStyles.None,out time))throw new InvalidDataException("Vérifiez la date et l’heure HH:mm.");
       var local=date.Value.Date+time.TimeOfDay;
       if(TimeZoneInfo.Local.IsInvalidTime(local)||TimeZoneInfo.Local.IsAmbiguousTime(local)||local.ToUniversalTime()<=utc)throw new InvalidDataException("Choisissez une heure future non ambiguë.");
       utc=local.ToUniversalTime();
    }
    if(media!=""&&!Ask("Copier cette pièce dans le lot local ?\n"+media))return;
    var j=Core.Plan(fb?"Facebook":"WhatsApp",Box("TitleBox").Text,Box("Body").Text,Box("Targets").Text,media,utc);
    Core.Save(root,j);jobs.Insert(0,j);Reset();Refresh(j);Page(1);Tick();
 }
 void Refresh(Job j){
    var t=Get<DataGrid>("Table");t.ItemsSource=null;t.ItemsSource=jobs;t.SelectedItem=j??jobs.FirstOrDefault();
    Label("Empty").Visibility=jobs.Count==0?Visibility.Visible:Visibility.Collapsed;
    Label("Total").Text=jobs.Count+" mission(s)    /    "+jobs.Count(x=>x.state=="Planifiée")+" planifiée(s)";Review();
 }
 void Change(Action<Job> action){
    Job j=current;var state=j.state;int pos=j.cursor;var issue=j.issue;
    try{action(j);Core.Save(root,j);}catch{j.state=state;j.cursor=pos;j.issue=issue;throw;}Refresh(j);
 }
 async void Tick(){
    if(busy)return;
    var j=jobs.FirstOrDefault(x=>Core.Due(x,DateTime.UtcNow));if(j==null)return;
    busy=true;
    try{j.state="Préparation";Core.Save(root,j);Refresh(current);await Task.Run(()=>Core.Pack(root,j));j.state="Prête";Core.Save(root,j);}
    catch(Exception e){j.state="Bloquée";j.issue=e.Message;Try(()=>Core.Save(root,j));}
    finally{busy=false;Refresh(current);}
 }
 string Lot(Job j){return Path.Combine(root,j.id,"lot");}
 void Review(){
    var j=current;bool exists=j!=null&&Directory.Exists(Lot(j));
    bool ready=exists&&j.cursor<j.targets.Length&&new[]{"Prête","En revue","À vérifier"}.Contains(j.state);
    Btn("Go").IsEnabled=Btn("Copy").IsEnabled=ready;Btn("Done").IsEnabled=ready&&j.state!="Prête";
    Btn("Folder").IsEnabled=exists;Btn("Clone").IsEnabled=j!=null;
    Btn("Pause").IsEnabled=j!=null&&(j.state=="Planifiée"||j.state=="En pause");
    Btn("Pause").Content=j!=null&&j.state=="En pause"?"Reprendre":"Suspendre";
    Btn("Cancel").IsEnabled=j!=null&&!new[]{"Terminée","Annulée","Préparation"}.Contains(j.state);
    Label("JobTitle").Text=j==null?"Suivi":j.state+"   /   "+(j.cursor<j.targets.Length?String.Join("  •  ",j.Current):j.title);
    Box("Review").Text=j==null?"":j.Text;
    Label("Reason").Text=j==null?"Sélectionnez une mission.":j.issue??(ready?(j.Facebook?"Copiez le texte puis ouvrez le groupe.":"Vérifiez le compte actif et le brouillon WhatsApp.")+(j.file!=""?" Ajoutez manuellement le média du lot.":""):"Suivi local. Aucun envoi automatique.");
 }
 void Open(){
    var j=current;
    if(!Ask("Ouvrir dans le navigateur par défaut ?\n"+String.Join("  ",j.Current)+"\n"+(j.Facebook?"Collez le texte dans le groupe.":"WhatsApp recevra le numéro et le texte via une URL pouvant rester dans l’historique.")+"\nVérifiez le compte et les éventuels traitements précédents."))return;
    Change(x=>{x.state="En revue";x.issue=null;});
    try{Process.Start(new ProcessStartInfo(j.Url){UseShellExecute=true});}catch{Change(x=>{x.state="À vérifier";x.issue="Ouverture non confirmée.";});}
 }
}
}
