using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Controls;
namespace Saadiya {
class Bot {
 public string Name{get;set;}public string FileName{get;set;}public string Status{get;set;}public string Instances{get;set;}
 public string full;
}
partial class Studio {
 readonly Dictionary<string,Process> active=new Dictionary<string,Process>();
 readonly Dictionary<string,string> last=new Dictionary<string,string>();
 Bot picked{get{return Get<DataGrid>("Bots").SelectedItem as Bot;}}
 void Note(string s){var t=Box("Log");t.AppendText(DateTime.Now.ToString("HH:mm:ss")+"   "+s+Environment.NewLine);t.ScrollToEnd();}
 void InitBots(){
    Bind("Refresh",Scan);
    Bind("Run",()=>{
        var b=picked;
        if(b==null||!File.Exists(b.full)){Note("Sélectionnez un programme installé.");return;}
        if(active.Count>0){Note("Un programme est déjà suivi.");return;}
        if(!Ask("Lancer cette installation V1 avec sa configuration existante ?\n\n"+b.full+"\n\nElle peut publier ou envoyer immédiatement sur plusieurs comptes, indépendamment de la mission V2. Vérifiez son origine, ses destinataires et son profil avant de confirmer."))return;
        StartBot(b.FileName,b.full,"");
    });
    Bind("Stop",()=>{
        Process p;
        if(picked==null||!active.TryGetValue(picked.FileName,out p)){Note("Sélectionnez un lanceur en cours.");return;}
        Note(p.CloseMainWindow()?"Fermeture demandée. Vérifiez les fenêtres enfants.":"Aucune fenêtre à fermer. Utilisez les commandes du robot V1.");
    });
 }
 void StartBot(string key,string path,string args){
    if(active.Count>0)throw new InvalidOperationException();
    var p=new Process{StartInfo=new ProcessStartInfo(path,args){UseShellExecute=false,WorkingDirectory=Path.GetDirectoryName(path),CreateNoWindow=false}};
    if(!p.Start())throw new IOException("Démarrage refusé.");
    active.Add(key,p);Note(key+" • PID "+p.Id);Scan();
    p.Exited+=delegate{w.Dispatcher.BeginInvoke(new Action(()=>{
        var code=p.ExitCode;active.Remove(key);last[key]="Sortie "+code;Note(key+" • code "+code+" • vérifier le résultat et les éventuels processus enfants.");p.Dispose();Scan();
    }));};
    p.EnableRaisingEvents=true;
 }
 void Scan(){
    string selected=picked==null?"":picked.FileName;
    var data=new List<Bot>();
    foreach(var item in new[]{"Facebook:fb_robot:bon","Multi Facebook:multi_fb:bon","Commentaires FB:fb_comment:bon","WhatsApp:wa:wabon","WhatsApp CRM:wa_crm:wabon","Instagram:insta:instabon","LinkedIn Emploi:in_job:inbon","YouTube:ytb:ytbon","Pinterest:pin:pinbon","X:x:xbon","TikTok:tok:tokbok","Reddit:reddit:redditbon","Telegram:telegram:grambon","Snapchat:snap:snapbon","Blog:blog:blogbon","E-mail:mail:mailbon"}){
        var parts=item.Split(':');var key=parts[1]+".exe";
        var dir=Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var matches=new[]{"saadiya","sadiya"}.Select(n=>Path.Combine(dir,n,"resources","tools",key)).Where(File.Exists).ToArray();
        string count="—";string source=@"C:\"+parts[2];
        try{if(Directory.Exists(source))count=Directory.GetDirectories(source,"robot*").Count(x=>System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(x),@"^robot[0-9]+$")).ToString();}catch{count="Indisponible";}
        data.Add(new Bot{Name=parts[0],FileName=key,full=matches.Length==1?matches[0]:null,Instances=count,Status=active.ContainsKey(key)?"En cours":matches.Length==0?"Absent":matches.Length>1?"Chemin ambigu":last.ContainsKey(key)?last[key]:"Détecté"});
    }
    var t=Get<DataGrid>("Bots");t.ItemsSource=data;t.SelectedItem=data.FirstOrDefault(x=>x.FileName==selected);
    Btn("Run").IsEnabled=active.Count==0;Btn("Stop").IsEnabled=active.Count>0;
 }
}
}
