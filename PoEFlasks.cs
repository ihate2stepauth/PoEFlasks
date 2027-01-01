using System;
using System.Drawing;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
sealed class Status : Form {
 readonly Stopwatch timer=new Stopwatch();
 protected override bool ShowWithoutActivation {get{return true;}}
 protected override CreateParams CreateParams {
  get {
   var cp=base.CreateParams;
   cp.ExStyle |= 0x08000000|0x80000|0x80|0x20; // no activation, layered, tool, click-through
   return cp;
  }
 }
 public Status(){
  FormBorderStyle=FormBorderStyle.None;
  StartPosition=FormStartPosition.Manual;
  AutoScaleMode=AutoScaleMode.None;
  ShowInTaskbar=false;
  TopMost=true;
  DoubleBuffered=true;
  BackColor=Color.Black;
  ClientSize=new Size(420,82);
 }
 public void Flash(bool active,Point center){
  Text=active?"FLASKS ON":"FLASKS OFF";
  Location=new Point(center.X-Width/2,center.Y-Height/2);
  if(!Visible)Show();
  Refresh();
  timer.Restart();
 }
 public void Pump(){
  Application.DoEvents();
  if(Visible && timer.ElapsedMilliseconds>=1500)Hide();
 }
 protected override void OnPaint(PaintEventArgs e){
  using(var face=new Font("Segoe UI",44,FontStyle.Bold,GraphicsUnit.Pixel))
   TextRenderer.DrawText(e.Graphics,Text,face,ClientRectangle,Color.Red,
    TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine);
 }
}
class Flasks {
 static Point[] Defaults(){return new[]{new Point(198,1495),new Point(2309,1457)};}
 [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
 [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr w,out int pid);
 [DllImport("user32.dll")] static extern bool GetClientRect(IntPtr w,out Rectangle r);
 [DllImport("user32.dll")] static extern bool ClientToScreen(IntPtr w,ref Point p);
 [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);
 [DllImport("user32.dll")] static extern bool GetCursorPos(out Point p);
 [DllImport("user32.dll")] static extern void keybd_event(byte vk,byte scan,uint flags,UIntPtr extra);
 static bool[] held=new bool[256];
 static bool Down(int k){return GetAsyncKeyState(k)<0;}
 static bool Hit(int k){bool d=Down(k), edge=d&&!held[k];held[k]=d;return edge;}
 static bool Game(IntPtr w,out Point origin){
  origin=new Point(); Rectangle r; int id;
  if(w==IntPtr.Zero||!GetClientRect(w,out r)||r.Width!=2560||r.Height!=1600||!ClientToScreen(w,ref origin))return false;
  GetWindowThreadProcessId(w,out id);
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
 static bool ValidY(int y){return y>=1111 && y<1596;}
 static bool Ready(int misses,long now,long last){return misses>=3&&now-last>=2000;}
 [STAThread]
 static void Main(string[] args){
  if(args.Length>0&&args[0]=="test"){
   if(ValidY(1110)||!ValidY(1111)||!ValidY(1595)||ValidY(1596))throw new Exception();
   if(!Filled(Color.Red,0)||!Filled(Color.Blue,1)||Filled(Color.Gray,0)||Filled(Color.Red,1)||Ready(2,3000,0)||Ready(3,1999,0)||!Ready(3,2000,0))throw new Exception();
   if(Defaults()[0]!=new Point(198,1495)||Defaults()[1]!=new Point(2309,1457))throw new Exception(); Console.WriteLine("Defaults, bounds, color and cooldown tests passed");return;
  }
  SetProcessDPIAware();
  var area=Screen.PrimaryScreen.Bounds;
  Point center=new Point(area.Left+area.Width/2,area.Top+area.Height/2);
  if(args.Length>0&&args[0]=="preview"){
   using(var preview=new Status()){
    var focus=GetForegroundWindow();
    foreach(bool active in new[]{true,false}){
     preview.Flash(active,center);
     Console.WriteLine("Bounds {0} center {1} focus {2} -> {3} visible {4}",preview.Bounds,center,focus,GetForegroundWindow(),preview.Visible); if(!preview.Visible||preview.Left+preview.Width/2!=center.X||preview.Top+preview.Height/2!=center.Y||GetForegroundWindow()!=focus)throw new Exception("Placement or focus");
     for(int j=0;j<40;j++){preview.Pump();Thread.Sleep(50);}
     if(preview.Visible)throw new Exception("Timeout");
    }
    Console.WriteLine("Overlay preview passed");
   }
   return;
  }
  bool first;
  using(var mutex=new Mutex(true,"PoEFlasksLocal1",out first)){
   if(!first)return;
   Point[] pos=Defaults(); int[] misses=new int[2];
   Console.WriteLine("PoE 1 | 2560 x 1600 borderless | OFF | Automation risks a ban.");
   for(int i=0;i<2;i++)Console.WriteLine("Saved slot "+(i+1)+" "+pos[i]);
   Console.WriteLine("F8 toggles with both spots filled. F9 exits. F6/F7 adjust life/mana for this session. Pause before typing or opening menus.");
   long[] last={-2000,-2000}; var clock=Stopwatch.StartNew();
   bool on=false; IntPtr target=IntPtr.Zero;
   using(var overlay=new Status())
   using(var b=new Bitmap(11,7))
   using(var g=Graphics.FromImage(b)){
    Func<Point,int,bool> sample=(pt,i)=>{
     g.CopyFromScreen(pt.X-5,pt.Y-3,0,0,b.Size);
     int count=0;
     for(int x=0;x<11;x++)for(int y=0;y<7;y++)if(Filled(b.GetPixel(x,y),i))count++;
     return count>=30;
    };
    overlay.Flash(false,center);
    while(true){
     overlay.Pump();
     Thread.Sleep(70);
     if(Hit(120))return;
     bool life=Hit(117),mana=Hit(118),toggle=Hit(119);
     if(!on&&!life&&!mana&&!toggle)continue;
     try{
      IntPtr w=GetForegroundWindow();Point o;
      if(on&&(toggle||target!=w||Down(13)||Down(27))){on=false;overlay.Flash(false,center);continue;}
      if(!Game(w,out o))throw new Exception("Focus PoE 1 at 2560x1600.");
      center=new Point(o.X+1280,o.Y+800);
      if(life||mana){
       on=false;int i=life?0:1;Point p;
       if(!GetCursorPos(out p)||!ValidY(p.Y-o.Y)||p.X<o.X+6||p.X>=o.X+2554||(life?p.X>o.X+600:p.X<o.X+1960)||!sample(p,i))throw new Exception("Select a solid colored spot on the correct globe.");
       pos[i]=new Point(p.X-o.X,p.Y-o.Y);
       Console.WriteLine("Saved slot "+(i+1)+" "+pos[i]);overlay.Flash(false,center);continue;
      }
      if(toggle){

       for(int i=0;i<2;i++)if(!sample(new Point(o.X+pos[i].X,o.Y+pos[i].Y),i))throw new Exception("Both spots must be filled to start.");
       target=w;on=true;Array.Clear(misses,0,2);overlay.Flash(true,center);continue;
      }
      for(int i=0;i<2;i++){
       if(Down(49+i))last[i]=clock.ElapsedMilliseconds;
       bool full=sample(new Point(o.X+pos[i].X,o.Y+pos[i].Y),i);
       misses[i]=full?0:misses[i]+1;
       if(Ready(misses[i],clock.ElapsedMilliseconds,last[i])&&!Down(16)&&!Down(17)&&!Down(18)&&GetForegroundWindow()==target){
        byte key=(byte)(49+i),scan=(byte)(2+i);
        keybd_event(key,scan,0,UIntPtr.Zero);
        try{Thread.Sleep(35);}finally{keybd_event(key,scan,2,UIntPtr.Zero);}
        last[i]=clock.ElapsedMilliseconds; misses[i]=0;
       }
      }
     }catch(Exception e){on=false;Console.WriteLine("OFF: "+e.Message);overlay.Flash(false,center);}
    }
   }
  }
 }
}
