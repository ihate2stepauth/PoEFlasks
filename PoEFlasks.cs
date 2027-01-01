using System;
using System.Drawing;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
class Flasks {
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
 static void Main(string[] args){
  if(args.Length>0&&args[0]=="test"){
   if(ValidY(1110)||!ValidY(1111)||!ValidY(1595)||ValidY(1596))throw new Exception();
   if(!Filled(Color.Red,0)||!Filled(Color.Blue,1)||Filled(Color.Gray,0)||Filled(Color.Red,1)||Ready(2,3000,0)||Ready(3,1999,0)||!Ready(3,2000,0))throw new Exception();
   Console.WriteLine("Color and cooldown tests passed");return;
  }
  SetProcessDPIAware();
  bool first;
  using(var mutex=new Mutex(true,"PoEFlasksLocal1",out first)){
   if(!first)return;
   Console.WriteLine("PoE 1 | 2560 x 1600 borderless | OFF | Automation risks a ban.\nWith globes full, hover over red at half usable height and tap F6.\nHover over blue at one quarter usable height from bottom and tap F7.\nMove cursor away. F8 toggles, F9 exits. Pause before typing or opening menus.\nHigh beep = on, low = off, double = failed. Focus loss disarms.");
   Point[] pos=new Point[2]; bool[] set=new bool[2]; int[] misses=new int[2];
   long[] last={-2000,-2000}; var clock=Stopwatch.StartNew();
   bool on=false; IntPtr target=IntPtr.Zero;
   using(var b=new Bitmap(11,7))
   using(var g=Graphics.FromImage(b)){
    Func<Point,int,bool> sample=(pt,i)=>{
     g.CopyFromScreen(pt.X-5,pt.Y-3,0,0,b.Size);
     int count=0;
     for(int x=0;x<11;x++)for(int y=0;y<7;y++)if(Filled(b.GetPixel(x,y),i))count++;
     return count>=30;
    };
    while(true){
     Thread.Sleep(70);
     if(Hit(120))return;
     bool life=Hit(117),mana=Hit(118),toggle=Hit(119);
     if(!on&&!life&&!mana&&!toggle)continue;
     try{
      IntPtr w=GetForegroundWindow();Point o;
      if(on&&(toggle||target!=w||Down(13)||Down(27))){on=false;Console.Beep(400,120);continue;}
      if(!Game(w,out o))throw new Exception("Focus PoE 1 at 2560x1600.");
      if(life||mana){
       on=false;int i=life?0:1;Point p;set[i]=false;
       if(!GetCursorPos(out p)||!ValidY(p.Y-o.Y)||p.X<o.X+6||p.X>=o.X+2554||(life?p.X>o.X+600:p.X<o.X+1960)||!sample(p,i))throw new Exception("Select a solid colored spot on the correct globe.");
       pos[i]=new Point(p.X-o.X,p.Y-o.Y);set[i]=true;
       Console.WriteLine("Saved slot "+(i+1)+" "+pos[i]);Console.Beep(800,100);continue;
      }
      if(toggle){
       if(!set[0]||!set[1])throw new Exception("Calibrate both globes first.");
       for(int i=0;i<2;i++)if(!sample(new Point(o.X+pos[i].X,o.Y+pos[i].Y),i))throw new Exception("Both spots must be filled to start.");
       target=w;on=true;Array.Clear(misses,0,2);Console.Beep(1200,120);continue;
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
     }catch(Exception e){on=false;Console.WriteLine("OFF: "+e.Message);Console.Beep(350,90);Console.Beep(350,90);}
    }
   }
  }
 }
}

