using System;
using System.Drawing;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using System.IO;
class Flasks : Form {
 [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
 [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr w,out int pid);
 [DllImport("user32.dll")] static extern bool GetClientRect(IntPtr w,out Rectangle r);
 [DllImport("user32.dll")] static extern bool ClientToScreen(IntPtr w,ref Point p);
 [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);
 [DllImport("user32.dll")] static extern bool GetCursorPos(out Point p);
 [DllImport("user32.dll")] static extern void keybd_event(byte vk,byte scan,uint flags,UIntPtr extra);
 [DllImport("user32.dll")] static extern bool IsWindow(IntPtr handle);
 static bool[] held=new bool[256];
 static bool Down(int k){return GetAsyncKeyState(k)<0;}
 static bool Hit(int k){bool d=Down(k), edge=d&&!held[k];held[k]=d;return edge;}
 static bool Game(IntPtr w,out Point origin,out Size size){
  size=Size.Empty;origin=new Point(); Rectangle r; int id;
  if(w==IntPtr.Zero||!GetClientRect(w,out r)||r.Width<640||r.Height<480||!ClientToScreen(w,ref origin))return false;
  size=r.Size; GetWindowThreadProcessId(w,out id);
  using(var p=Process.GetProcessById(id)){
   switch(p.ProcessName.ToLowerInvariant()){
    case "pathofexile":case "pathofexile_x64":case "pathofexilesteam":case "pathofexile_x64steam":return true;
   }
  }return false;
 }
 static bool Filled(Color c,int i){
  int v=i==0?c.R:c.B,other=i==0?c.B:c.R;
  return v>=55&&v>other+24&&v>c.G+15;
 }
 static bool Ready(int misses,long now,long last){return misses>=3&&now-last>=2000;}
 static readonly Size reference=new Size(2560,1600);
 Size current=reference;
 PointF[] anchors={new PointF(198,1495),new PointF(2309,1457)};
 int[] baseline={50,25};
 NumericUpDown[] percent=new NumericUpDown[2],height=new NumericUpDown[2];
 Label[] points=new Label[2];
 Label status,resolution;
 string file=Path.Combine(Application.StartupPath,"PoEFlasks.ini");
 bool on,loading=true;
 IntPtr target;
 int[] misses=new int[2];
 long[] last={-2000,-2000};
 Stopwatch clock=Stopwatch.StartNew();
 Bitmap bitmap=new Bitmap(11,7);
 Graphics graphics;
 System.Windows.Forms.Timer timer=new System.Windows.Forms.Timer();
 static Point Locate(Size s,PointF a,int start,int value,int span){
  double k=s.Height/1600.0;
  return new Point((int)Math.Round(a.X*s.Width/2560.0),(int)Math.Round((a.Y+(start-value)*span/100.0)*k));
 }
 Point Position(int i){
  return Locate(current,anchors[i],baseline[i],(int)percent[i].Value,(int)height[i].Value);
 }
 Label Caption(string t,int x,int y,int width,float font,Color color){
  var l=new Label{Text=t,Left=x,Top=y,Width=width,Height=30,ForeColor=color,Font=new Font("Segoe UI",font*1.4f,GraphicsUnit.Pixel)};
  Controls.Add(l);return l;
 }
 NumericUpDown Number(int x,int y,int value,int max){
  var n=new NumericUpDown{Left=x,Top=y,Width=85,Maximum=max,Minimum=1,Value=value,Font=new Font("Segoe UI",17,GraphicsUnit.Pixel)};
  n.ValueChanged+=delegate{if(!loading){Stop("Settings changed");RefreshPoints();SaveSettings();}};
  Controls.Add(n);return n;
 }
 void RefreshPoints(){
  for(int i=0;i<2;i++){Point p=Position(i);points[i].Text=p.X+" , "+p.Y;}
 }
 void Stop(string reason){on=false;status.ForeColor=Color.Wheat;status.Text="OFF   /   "+reason;}
 void SaveSettings(){
  try{
   string[] lines=new string[2];
   for(int i=0;i<2;i++)lines[i]=String.Format(System.Globalization.CultureInfo.InvariantCulture,"{0} {1} {2} {3} {4}",anchors[i].X,anchors[i].Y,baseline[i],percent[i].Value,height[i].Value);
   File.WriteAllLines(file,lines);
  }catch(Exception){Stop("Could not save settings in the app folder.");}
 }
 void ResetValues(){
  loading=true;
  anchors[0]=new PointF(198,1495);anchors[1]=new PointF(2309,1457);
  for(int i=0;i<2;i++){baseline[i]=i==0?50:25;percent[i].Value=baseline[i];height[i].Value=200;}
  loading=false;RefreshPoints();
 }
 Flasks(){
  Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
  Text="PoEFlasks   /   Path of Exile 1";ClientSize=new Size(560,440);
  FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;
  BackColor=Color.FromArgb(24,29,39);Color muted=Color.LightSteelBlue;
  Caption("Flask controls",24,17,265,16,Color.White);
  resolution=Caption("Default   2560 × 1600",321,24,220,10,muted);
  status=Caption("",24,60,525,10,Color.Wheat);Stop("Focus PoE with both globes filled and press F8.");
  Caption("FLASK",24,105,120,9,muted);Caption("USE BELOW %",160,105,115,9,muted);
  Caption("HEIGHT (PX)",291,105,110,9,muted);Caption("SAMPLE X, Y",422,105,130,9,muted);
  for(int i=0;i<2;i++){
   int y=133+48*i;
   Caption(i==0?"1    Life":"2    Mana",24,y,130,13,i==0?Color.LightSalmon:Color.LightSkyBlue);
   percent[i]=Number(160,y,baseline[i],100);height[i]=Number(291,y,200,500);
   points[i]=Caption("",422,y+3,130,11,Color.White);
  }
  int bottom=228;
  Action<string,Color> line=(message,color)=>{
   Label label=Caption(message,24,bottom,512,10,color);
   label.Height=label.GetPreferredSize(new Size(512,0)).Height+4;
   bottom=label.Bottom+6;
  };
  line("Fill estimates use color. Height is the usable globe height at 1600p.",muted);
  line("With both globes full, hover at the selected percentage from the bottom of each globe.",muted);
  line("F6    Save the life position",Color.LightSalmon);
  line("F7    Save the mana position",Color.LightSkyBlue);
  line("F8    Toggle flasks          F9    Exit",Color.White);
  line("Flasks stay active in chat and menus. Alt-Tab back to resume automatically.",muted);
  line("Automation risks an account ban.",Color.Wheat);
  ClientSize=new Size(560,bottom+72);
  var reset=new Button{Text="Restore defaults",Left=24,Top=bottom+10,Width=180,Height=36,FlatStyle=FlatStyle.Flat,ForeColor=Color.White};
  reset.Click+=delegate{ResetValues();Stop("Defaults restored");SaveSettings();};Controls.Add(reset);
  Caption("Settings save automatically",245,bottom+17,300,10,muted);
  if(File.Exists(file))try{
   string[] lines=File.ReadAllLines(file);
   for(int i=0;i<2;i++){
    var fields=lines[i].Split(' ');
    anchors[i]=new PointF(float.Parse(fields[0],System.Globalization.CultureInfo.InvariantCulture),float.Parse(fields[1],System.Globalization.CultureInfo.InvariantCulture));
    baseline[i]=int.Parse(fields[2]);percent[i].Value=int.Parse(fields[3]);height[i].Value=int.Parse(fields[4]);
   }
  }catch{ResetValues();Stop("Invalid settings. Using defaults.");}
  loading=false;RefreshPoints();graphics=Graphics.FromImage(bitmap);
  timer.Interval=70;timer.Tick+=Tick;timer.Start();
  FormClosed+=delegate{timer.Dispose();graphics.Dispose();bitmap.Dispose();};
 }
 bool Sample(Point o,Point p,int i){
  if(p.X<5||p.Y<3||p.X>=current.Width-5||p.Y>=current.Height-3)throw new Exception("Sample outside game. Adjust height or recalibrate.");
  graphics.CopyFromScreen(o.X+p.X-5,o.Y+p.Y-3,0,0,bitmap.Size);
  int count=0;
  for(int x=0;x<11;x++)for(int y=0;y<7;y++)if(Filled(bitmap.GetPixel(x,y),i))count++;
  return count>=30;
 }
 void Tick(object sender,EventArgs args){
  if(Hit(120)){Close();return;}
  bool life=Hit(117),mana=Hit(118),toggle=Hit(119);
  try{
   IntPtr w=GetForegroundWindow();Point o;Size s;
   if(on&&toggle){Stop("Paused. Press F8 in PoE to resume.");Console.Beep(400,100);return;}
   if(on && w!=target){
    if(!IsWindow(target)){Stop("Game closed.");return;}
    Array.Clear(misses,0,2);
    status.Text="ON   /   Waiting for PoE focus. F8 to turn off.";
    return;
   }
   if(!Game(w,out o,out s)){if(on||toggle||life||mana)Stop("Focus Path of Exile 1 first.");return;}
   if(current!=s||resolution.Text.StartsWith("Default")){
    current=s;resolution.Text="Detected   "+s.Width+" × "+s.Height;RefreshPoints();
    if(on){Stop("Resolution changed. Check samples before restarting.");return;}
   }
   if(life||mana){
    on=false;int i=life?0:1;Point p;
    if(!GetCursorPos(out p))throw new Exception("Cursor unavailable.");
    p.Offset(-o.X,-o.Y);
    if(p.Y<s.Height*.65||(life?p.X>s.Width*.25:p.X<s.Width*.75)||!Sample(o,p,i))throw new Exception("Select a colored spot on the correct globe.");
    anchors[i]=new PointF(p.X*2560f/s.Width,p.Y*1600f/s.Height);baseline[i]=(int)percent[i].Value;
    RefreshPoints();Stop("Saved slot "+(i+1)+" "+p);SaveSettings();Console.Beep(800,100);return;
   }
   if(toggle){
    for(int i=0;i<2;i++)if(!Sample(o,Position(i),i))throw new Exception("Slot "+(i+1)+" needs a filled globe or recalibration.");
    target=w;on=true;Array.Clear(misses,0,2);status.Text="ON   /   F8 to pause";status.ForeColor=Color.Aquamarine;Console.Beep(1200,100);return;
   }
   if(!on)return;
   status.Text="ON   /   F8 to pause";
   for(int i=0;i<2;i++){
    if(Down(49+i))last[i]=clock.ElapsedMilliseconds;
    misses[i]=Sample(o,Position(i),i)?0:misses[i]+1;
    if(Ready(misses[i],clock.ElapsedMilliseconds,last[i])&&!Down(16)&&!Down(17)&&!Down(18)&&GetForegroundWindow()==target){
     byte key=(byte)(49+i),scan=(byte)(2+i);
     keybd_event(key,scan,0,UIntPtr.Zero);
     try{Thread.Sleep(35);}finally{keybd_event(key,scan,2,UIntPtr.Zero);}
     last[i]=clock.ElapsedMilliseconds;misses[i]=0;
    }
   }
  }catch(Exception ex){Stop(ex.Message);Console.Beep(350,100);}
 }
 [STAThread] static int Main(string[] args){
  SetProcessDPIAware();Application.EnableVisualStyles();
  if(args.Length>0&&args[0]=="test"){
   using(var f=new Flasks()){
    f.loading=true;
    if(f.Position(0)!=new Point(198,1495)||f.Position(1)!=new Point(2309,1457)||!Filled(Color.Red,0)||!Filled(Color.Blue,1)||Ready(2,3000,0)||!Ready(3,2000,0))return 1;
    f.percent[0].Value=60;f.current=new Size(1280,800);
    if(f.Position(0)!=new Point(99,738))return 2;
   }return 0;
  }
  bool first;
  using(var mutex=new Mutex(true,"PoEFlasksLocal1",out first)){
   if(first)Application.Run(new Flasks());
   else MessageBox.Show("PoEFlasks is already running. Press F9 to exit the old copy, then reopen this app.");
  }return 0;
 }
}



