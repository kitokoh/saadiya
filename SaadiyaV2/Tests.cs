using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Threading;
using System.Reflection;
namespace Saadiya {
partial class Studio {
 void Assert(bool ok,string name){
   if(!ok)throw new InvalidOperationException(name);
   File.AppendAllText(Path.Combine(root,"tests.log"),"OK "+name+Environment.NewLine);
 }
 void Check(){
    w.Show();w.UpdateLayout();Page(0);
    var now=DateTime.UtcNow;
    var j=Core.Plan("Facebook","Test","Essai","https://www.facebook.com/groups/123/\nhttps://facebook.com/groups/123","",now);
    Assert(j.targets.Length==1,"deduplication");
    bool invalid=false;
    try{Core.Group("https://facebook.com.example.org/groups/123");}catch(InvalidDataException){invalid=true;}
    Assert(invalid,"invalid host");
    Core.Save(root,j);Assert(Core.Due(j,now),"due");
    var lot=Core.Pack(root,j);Import(Path.Combine(lot,"data.json"));Assert(Box("Body").Text=="Essai","Facebook import");
    j.state="En revue";Core.Save(root,j);var copy=Core.Restore(Path.Combine(root,j.id));Assert(copy.state=="À vérifier","recovery");
    Core.Advance(copy);Assert(copy.state=="Terminée","manual completion");
    var wa=Core.Plan("WhatsApp","Test","Bonjour {name}","Ada | +12025550123\nIsa|+12025550124","",now.AddHours(1));
    Assert(!Core.Due(wa,now),"future");
    var dst=Core.Pack(root,wa);Get<RadioButton>("WA").IsChecked=true;
    Import(Path.Combine(dst,"wamessage.json"));Targets(Path.Combine(dst,"wacontact.json"));
    Assert(Label("Sample").Text=="Bonjour Ada","WhatsApp import");
    jobs.Add(copy);Refresh(copy);Page(1);w.UpdateLayout();Page(2);w.UpdateLayout();
    StartBot("witness",Assembly.GetExecutingAssembly().Location,"--witness");
    var until=DateTime.UtcNow.AddSeconds(10);
    while(active.Count>0&&DateTime.UtcNow<until){w.Dispatcher.Invoke(DispatcherPriority.Background,new Action(()=>{}));Thread.Sleep(25);}
    Assert(active.Count==0&&last["witness"]=="Sortie 7","witness exit");
    w.Close();
 }
}
}
