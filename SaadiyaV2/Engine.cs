using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using System.Security.Cryptography;

namespace Saadiya {
 public class Message {public string text,image,pdf,video;}
 public class Contact {public string name,phone;}
 public class FileV1 {public Message[] posts; public object[] groups;}
 public class Job {
    public string id,channel,title,body,file,hash,state,issue;
    public string[] targets;
    public long due;
    public int cursor;
    public string Title {get{return title;}} public string State {get{return state;}} public string Channel {get{return channel;}} public string When {get{return new DateTime(due,DateTimeKind.Utc).ToLocalTime().ToString("dd/MM/yyyy   HH:mm");}}
    public string Count {get{return cursor+" / "+targets.Length;}}
    public bool Facebook {get{return channel=="Facebook";}}
    public string[] Current {get{return targets[Math.Min(cursor,targets.Length-1)].Split('|');}}
    public string Text {get{return Facebook?body:body.Replace("{name}",Current[0]);}}
    public string Url {get{return Facebook?Current[0]:"https://web.whatsapp.com/send?phone="+Current[1]+"&text="+Uri.EscapeDataString(Text);}}
 }
 public static class Core {
    static JavaScriptSerializer Json(){return new JavaScriptSerializer{MaxJsonLength=4000000,RecursionLimit=16};}
    public static T Read<T>(string p){
        if(new FileInfo(p).Length>3000000)throw new InvalidDataException("Fichier supérieur à 3 Mo.");
        return Json().Deserialize<T>(File.ReadAllText(p,new UTF8Encoding(false,true)));
    }
    public static void Write(string path,object obj){
        var tmp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
        try{
            File.WriteAllText(tmp,Json().Serialize(obj),new UTF8Encoding(false));
            if(File.Exists(path))File.Replace(tmp,path,null);else File.Move(tmp,path);
        }finally{if(File.Exists(tmp))File.Delete(tmp);}
    }
    public static string Group(string raw){

        var m=Regex.Match(raw.Trim(),@"^https://(?:(?:www|m|web)\.)?facebook\.com/groups/([a-zA-Z0-9._-]{1,120})/?(?:\?[^#\s]*)?$",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
        if(!m.Success||m.Groups[1].Value.Trim('.').Length==0)throw new InvalidDataException("Lien de groupe Facebook invalide. Utilisez https://www.facebook.com/groups/identifiant/");
        return "https://www.facebook.com/groups/"+m.Groups[1].Value+"/";
    }
    public static string[] Targets(bool fb,string input){
        var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);var all=new List<string>();
        foreach(string line in input.Split('\n')){
            if(String.IsNullOrWhiteSpace(line))continue;
            if(fb){var u=Group(line);if(seen.Add(u))all.Add(u);}
            else {
                var pair=line.Split('|');
                if(pair.Length!=2||String.IsNullOrWhiteSpace(pair[0])||pair[0].Length>100||pair[0].Any(char.IsControl))throw new InvalidDataException("Format attendu : prénom | numéro international.");
                var number=Regex.Replace(pair[1],@"[\s()\-]","").TrimStart('+');
                if(!Regex.IsMatch(number,@"^[1-9][0-9]{6,14}$"))throw new InvalidDataException("Numéro international invalide. Incluez l’indicatif.");
                if(seen.Add(number))all.Add(pair[0].Trim()+"|"+number);
            }
            if(all.Count>500)throw new InvalidDataException("Maximum 500 destinations par mission.");
        }
        if(all.Count==0)throw new InvalidDataException("Ajoutez une destination.");
        return all.ToArray();
    }
    public static string[] ReadGroups(string path){
        var f=Read<FileV1>(path);
        if(f==null||f.groups==null)throw new InvalidDataException("Clé groups absente.");
        return f.groups.Select(g=>{
            var d=g as Dictionary<string,object>;
            return Group(d!=null&&d.ContainsKey("link")?Convert.ToString(d["link"]):Convert.ToString(g));
        }).ToArray();
    }
    public static string Digest(string p){
        using(var sha=SHA256.Create())using(var stream=File.OpenRead(p))return BitConverter.ToString(sha.ComputeHash(stream));
    }
    public static string Media(string path,bool fb){
        if(String.IsNullOrWhiteSpace(path))return "";
        if(!Regex.IsMatch(path,@"^[A-Za-z]:[\\/]")||path.Substring(2).Contains(":")||new DriveInfo(path.Substring(0,1)).DriveType!=DriveType.Fixed)
            throw new InvalidDataException("Sélectionnez un média sur un disque local.");
        var ext=Path.GetExtension(path).ToLowerInvariant();
        if(!new[]{".jpg",".jpeg",".png",".webp"}.Contains(ext)&&(fb||!(new[]{".pdf",".mp4"}.Contains(ext))))throw new InvalidDataException("Type de pièce incompatible avec ce canal.");
        var f=new FileInfo(path);
        if(!f.Exists||f.Length==0||f.Length>104857600||f.Attributes.HasFlag(FileAttributes.ReparsePoint))throw new InvalidDataException("Média absent, vide, lié ou supérieur à 100 Mo. Resélectionnez-le.");
        return f.FullName;
    }
    public static Job Plan(string channel,string title,string body,string targets,string file,DateTime utc){
        bool fb=channel=="Facebook";
        if(!fb&&channel!="WhatsApp")throw new InvalidDataException("Canal inconnu.");
        if(String.IsNullOrWhiteSpace(title)||String.IsNullOrWhiteSpace(body)||body.Length>8000||title.Length>100)throw new InvalidDataException("Saisissez un titre et un texte de 1 à 8 000 caractères.");
        var j=new Job{channel=channel,id=Guid.NewGuid().ToString("N"),title=title.Trim(),body=body,targets=Targets(fb,targets),due=utc.Ticks,state="Planifiée",file=Media(file,fb)};
        if(j.file!="")j.hash=Digest(j.file);
        return j;
    }
    public static bool Due(Job j,DateTime now){return j.state=="Planifiée"&&j.due<=now.Ticks;}
    public static string Pack(string root,Job j){
        string dest=Path.Combine(root,j.id,"lot");
        if(Directory.Exists(dest))throw new IOException("Lot déjà présent. Vérifiez son contenu.");
        string stage=dest+"-"+Guid.NewGuid().ToString("N");
        Directory.CreateDirectory(stage);
        var m=new Message{text=j.body};
        if(!String.IsNullOrEmpty(j.file)){
            var p=Media(j.file,j.Facebook);
            var ext=Path.GetExtension(p).ToLowerInvariant();
            var name="media"+ext;var tmp=Path.Combine(stage,name);
            File.Copy(p,tmp,false);
            if(Digest(tmp)!=j.hash){File.Delete(tmp);throw new IOException("Le média a changé depuis la planification. Recréez la mission.");}
            var full=Path.Combine(dest,name);
            if(ext==".pdf")m.pdf=full;else if(ext==".mp4")m.video=full;else m.image=full;
        }
        if(j.Facebook)Write(Path.Combine(stage,"data.json"),new{posts=new[]{new{text=m.text,image=m.image??""}},groups=j.targets});
        else {
            Write(Path.Combine(stage,"wamessage.json"),new[]{m});
            Write(Path.Combine(stage,"wacontact.json"),j.targets.Select(t=>new Contact{name=t.Split('|')[0],phone="+"+t.Split('|')[1]}).ToArray());
        }
        Directory.Move(stage,dest);
        return dest;
    }
    public static string StateFile(string root,Job j){return Path.Combine(root,j.id,"mission.json");}
    public static void Save(string root,Job j){
        Directory.CreateDirectory(Path.Combine(root,j.id));
        Write(StateFile(root,j),new{j.id,j.channel,j.title,j.body,j.file,j.hash,j.state,j.issue,j.targets,j.due,j.cursor});
    }
    public static Job Restore(string dir){
        var j=Read<Job>(Path.Combine(dir,"mission.json"));Guid id;
        if(j==null||!Guid.TryParseExact(j.id,"N",out id)||Path.GetFileName(dir)!=j.id||j.targets==null||j.cursor<0||j.cursor>j.targets.Length||j.due<0||j.due>DateTime.MaxValue.Ticks||String.IsNullOrWhiteSpace(j.body)||j.body.Length>8000||(!j.Facebook&&j.channel!="WhatsApp")||!Targets(j.Facebook,String.Join("\n",j.targets)).SequenceEqual(j.targets))throw new InvalidDataException("Mission endommagée.");
        if(j.state=="Préparation"||j.state=="En revue"){j.state="À vérifier";j.issue="Interruption. Vérifier le résultat avant de continuer.";}
        return j;
    }
    public static void Advance(Job j){
        if(j.state!="En revue" && j.state!="À vérifier" || j.cursor>=j.targets.Length)throw new InvalidOperationException("Aucune destination en revue.");
        j.cursor++;j.state=j.cursor==j.targets.Length?"Terminée":"Prête";j.issue=null;
    }
 }
}
