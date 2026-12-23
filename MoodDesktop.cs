using System.Linq;using W=System.Windows.Controls;using M=System.Windows.Media;using A=System.Windows.Media.Animation;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.IO;
using System.Collections.Generic;
class Desk:Form {
 static Color C(string s){return ColorTranslator.FromHtml("#"+s);}
 Color mint=C("62E7C3");
 Timer timer=new Timer();
 Label L(string s,int y,int size,int x=24){
 var l=new Label{Text=s,AutoSize=true,Location=new Point(x,y),Font=new Font("Segoe UI",size,FontStyle.Bold)};
 Controls.Add(l);return l;}
 Button B(string s,int x,int y,int w,Action a){
 var b=new Button{Text=s,Bounds=new Rectangle(x,y,w,40),FlatStyle=FlatStyle.Flat,BackColor=C("293247"),Cursor=Cursors.Hand};
 b.FlatAppearance.BorderSize=0;b.Click+=delegate{a();};Controls.Add(b);return b;}
 public Desk(){
 ForeColor=Color.White;BackColor=C("111724");Font=new Font("Segoe UI",10);FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;DoubleBuffered=true;
 Init();}
 [STAThread]static void Main(string[] args){
 Application.EnableVisualStyles();
 using(var m=new System.Threading.Mutex(false,"LocalModal"+Application.ExecutablePath.GetHashCode())){
 using(var f=new Desk()){
 if(args.Length>0 && args[0]=="--test"){f.Test();return;}
 if(!m.WaitOne(0)){MessageBox.Show("Уже запущено");return;}
 Application.Run(f);}}}

 [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern bool SystemParametersInfo(int a,int n,string s,int flags);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern bool SystemParametersInfo(int a,int n,System.Text.StringBuilder s,int flags);
 string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"MoodDesktopLocal");
 string[] palettes={"718BDD FFD7AA FFF3C9 B190AB 786B99 454575 222947","1977BF B4F3FA FFFAD4 77BCCE 418EAD 246881 103850","513A91 FF9974 FFDF90 BB6179 803E70 472E63 211C42","070E2B 445BA1 E2F4FF 354679 243261 151F45 080F26"};
 Bitmap Scene(int k,int width){
 var im=new Bitmap(width,width*9/16);
 var p=Array.ConvertAll(palettes[k].Split(' '),C);
 using(var g=Graphics.FromImage(im)){
 g.ScaleTransform(width/1920f,width/1920f);g.SmoothingMode=SmoothingMode.AntiAlias;
 using(var sky=new LinearGradientBrush(new Rectangle(0,0,1920,850),p[0],p[1],90f))g.FillRectangle(sky,0,0,1920,1080);
 Random rnd=new Random(31);
 if(k==3)for(int j=0;j<390;j++){int d=rnd.Next(1,5);g.FillEllipse(Brushes.White,rnd.Next(1920),rnd.Next(620),d,d);}
 int x=new[]{480,940,1400,1310}[k],y=new[]{475,225,510,260}[k];
 for(int i=14;i>=0;i--)using(var b=new SolidBrush(Color.FromArgb(i==0?255:6,p[2])))g.FillEllipse(b,x-88-i*14,y-88-i*14,176+i*28,176+i*28);
 for(int j=0;j<4;j++){
 var pts=new List<PointF>();pts.Add(new PointF(0,1080));
 for(int a=0;a<=1920;a+=3){
 double h=625+j*135+109*Math.Sin(a*.005+j*2)+42*Math.Cos(a*.013+j)+14*Math.Sin(a*.045)+rnd.Next(6);
 pts.Add(new PointF(a,(float)h));}
 pts.Add(new PointF(1920,1080));using(var b=new SolidBrush(p[3+j]))g.FillPolygon(b,pts.ToArray());}
 }return im;}
 int Now(){int h=DateTime.Now.Hour;return h<6?3:h<11?0:h<17?1:h<22?2:3;}
 PictureBox preview;Button[] tabs=new Button[4];Label info;Button auto;int selected,last=-1;bool running;
 string backup{get{return Path.Combine(dir,"original.txt");}}
 void SelectScene(int i){
 selected=i;pan.Value=positions[i];Describe();var old=preview.Image;string f=Assigned(i);
 Bitmap pic=Scene(i,960);
 if(f!=null&&File.Exists(f)){
 if(f.EndsWith(".mp4",StringComparison.OrdinalIgnoreCase)){
 using(var g=Graphics.FromImage(pic))using(var font=new Font("Segoe UI",25,FontStyle.Bold)){
 g.Clear(C("202C43"));g.DrawString("▶   "+tabs[i].Text,font,Brushes.Aquamarine,50,175);
 g.DrawString(Path.GetFileName(f),font,Brushes.White,new RectangleF(50,255,860,240));}}
 else try{using(var img=Image.FromFile(f)){using(var g=Graphics.FromImage(pic))g.DrawImage(img,0,0,960,540);}}catch(ArgumentException){}
 }
 preview.Image=pic;if(old!=null)old.Dispose();
 for(int j=0;j<4;j++)tabs[j].ForeColor=j==i?mint:Color.White;}
 void Apply(int i){if(Screen.AllScreens.Length>1){Live(null,false);return;}EndLive();
 try{
 Directory.CreateDirectory(dir);
 string path=Path.Combine(dir,i+".bmp");
 using(var img=Scene(i,3840))img.Save(path,System.Drawing.Imaging.ImageFormat.Bmp);
 if(!File.Exists(backup)){
 var sb=new System.Text.StringBuilder(2048);
 if(!SystemParametersInfo(115,sb.Capacity,sb,0))throw new Exception("Не удалось сохранить путь к обоям");
 File.WriteAllText(backup,sb.ToString());}
 Set(path);last=i;info.Text=(running?"Авто  •  ":"Применено  •  ")+tabs[i].Text;
 }catch(Exception e){Stop();MessageBox.Show(e.Message);}}
 void Set(string path){if(path!=""&&!File.Exists(path))throw new Exception("Файл обоев недоступен");if(!SystemParametersInfo(20,0,path,3))throw new Exception("Windows не удалось сменить фон");}
 void Stop(){running=false;timer.Stop();auto.Text="По времени";info.Text="Автосмена выключена";}
 void Restore(){bool live=surface!=null;EndLive();Stop();if(live){info.Text="Живые обои выключены";return;}try{if(!File.Exists(backup)){info.Text="Сохранённого фона пока нет";return;}Set(File.ReadAllText(backup));File.Delete(backup);info.Text="Исходный фон восстановлен";}catch(Exception e){MessageBox.Show(e.Message);}}
 void Init(){
 Text="Mood Desktop  •  2.3";
 L("Кадр ↔",16,9,205);
 pan=new TrackBar{Minimum=0,Maximum=100,Value=50,TickStyle=TickStyle.None,AutoSize=false,Bounds=new Rectangle(275,12,230,32),SmallChange=1,LargeChange=5};
 Controls.Add(pan);LoadPositions();
 pan.ValueChanged+=delegate{
 if(positions[selected]==pan.Value)return;
 positions[selected]=pan.Value;
 if(activePeriod==selected)ArrangeScreens();
 SavePan();};
 
 ClientSize=new Size(528,694);
 L("MOOD   /   DESKTOP",17,11).ForeColor=mint;
 preview=new PictureBox{Bounds=new Rectangle(24,56,480,270),SizeMode=PictureBoxSizeMode.StretchImage};Controls.Add(preview);
 for(int j=0;j<4;j++){int i=j;tabs[i]=B(new[]{"Утро 06","День 11","Вечер 17","Ночь 22"}[i],24+i*122,337,114,delegate{SelectScene(i);});}
 info=L("Предпросмотр",388,10);
 B("Показать",24,426,132,delegate{Stop();PlaySlot(selected);});
 auto=B("По времени",164,426,150,delegate{if(running){EndLive();Stop();return;}running=true;auto.Text="Остановить";timer.Start();SelectScene(Now());PlaySlot(selected);});
 B("Вернуть фон",322,426,182,Restore);
 timer.Interval=30000;timer.Tick+=delegate{if(last!=Now()){SelectScene(Now());PlaySlot(selected);}};
 assignment=L("",615,10);assignment.AutoSize=false;assignment.AutoEllipsis=true;assignment.Size=new Size(480,25);
 B("Назначить на выбранное время",24,640,300,SaveSlot);
 B("Снять назначение",332,640,172,delegate{try{File.Delete(Slot(selected));SelectScene(selected);if(running&&last==selected)PlaySlot(selected);}catch(Exception e){MessageBox.Show(e.Message);}});
 SelectScene(Now());Extras();}
 void Test(){
 dir=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString());
 Directory.CreateDirectory(dir);File.WriteAllText(panPath,"47");LoadPositions();
 for(int i=0;i<4;i++){SelectScene(i);if(pan.Value!=47)throw new Exception();pan.Value=10+i*25;}
 positions=new int[4];LoadPositions();
 for(int i=3;i>=0;i--){SelectScene(i);if(pan.Value!=10+i*25)throw new Exception();File.Delete(PanFile(i));}
 File.Delete(panPath);Directory.Delete(dir);}
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern IntPtr FindWindow(string c,string t);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern IntPtr FindWindowEx(IntPtr h,IntPtr after,string c,string t);
 [DllImport("user32.dll")]static extern IntPtr SendMessageTimeout(IntPtr h,int m,IntPtr w,IntPtr l,int flags,int ms,out IntPtr res);
 delegate bool EnumProc(IntPtr h,IntPtr arg);
 [DllImport("user32.dll")]static extern bool EnumWindows(EnumProc fn,IntPtr arg);
 [DllImport("user32.dll")]static extern bool GetClientRect(IntPtr h,out Rectangle r);
 [DllImport("shell32.dll")]static extern int SHGetKnownFolderPath(ref Guid id,int flags,IntPtr token,out IntPtr path);
 string downloads;
 ComboBox library;
 System.Windows.Interop.HwndSource surface;
 W.MediaElement player;
 void EndLive(){layout=null;source=null;
 if(player!=null){player.Close();player=null;}
 if(surface!=null){surface.Dispose();surface=null;}}

 [DllImport("user32.dll")]static extern bool IsWindowVisible(IntPtr h);
 IntPtr Worker(){
 IntPtr prog=FindWindow("Progman",null),result,worker=IntPtr.Zero;
 if(prog==IntPtr.Zero)return prog;
 for(int k=0;k<12;k++){
 if(k==1)foreach(int n in new[]{0,1})SendMessageTimeout(prog,0x52c,new IntPtr(13),new IntPtr(n),2,1200,out result);
 if(k>0)System.Threading.Thread.Sleep(60);
 EnumWindows(delegate(IntPtr h,IntPtr a){
 if(FindWindowEx(h,IntPtr.Zero,"SHELLDLL_DefView",null)!=IntPtr.Zero){
 IntPtr next=h;Rectangle r;
 while((next=FindWindowEx(IntPtr.Zero,next,"WorkerW",null))!=IntPtr.Zero){
 if(IsWindowVisible(next)&&GetClientRect(next,out r)&&r.Width>100&&r.Height>100&&FindWindowEx(next,IntPtr.Zero,"SHELLDLL_DefView",null)==IntPtr.Zero){worker=next;break;}}
 }
 return worker==IntPtr.Zero;},IntPtr.Zero);
 if(worker!=IntPtr.Zero)break;}
 return worker;}
 string Slot(int i){return Path.Combine(dir,"slot"+i+".txt");}
 string Assigned(int i){try{if(File.Exists(Slot(i)))return File.ReadAllText(Slot(i));}catch(IOException){}return null;}
 Label assignment;
 void Describe(){
 string f=Assigned(selected);
 assignment.Text=tabs[selected].Text+"   /   "+(f==null?"Встроенная сцена":Path.GetFileName(f));}
 void SaveSlot(){
 if(library.SelectedItem==null){info.Text="Выбери файл в списке загрузок";return;}
 try{
 Directory.CreateDirectory(dir);
 string name=(string)library.SelectedItem;
 string folder=Path.Combine(dir,"media"+selected);
 Directory.CreateDirectory(folder);
 string dest=Path.Combine(folder,name);
 bool replay=surface!=null&&last==selected;if(replay)EndLive();
 File.Copy(Path.Combine(downloads,name),dest,true);
 File.WriteAllText(Slot(selected),dest);
 SelectScene(selected);
 if(replay||(running&&selected==Now()))PlaySlot(selected);
 else info.Text="Сохранено • "+tabs[selected].Text+"   /   "+(running?"Авто включено":"Нажми «По времени» для автосмены");
 }catch(Exception e){MessageBox.Show(e.Message);}}
 void PlaySlot(int i){
 last=i;string f=Assigned(i);
 if(f!=null&&!File.Exists(f)){info.Text="Файл недоступен. Назначь его заново.";return;}
 if(f==null)Apply(i);else Live(f);}
 TrackBar pan;
 int activePeriod;
 int[] positions=new int[4];
 int ReadPan(string path,int fallback){
 try{int v;if(File.Exists(path)&&int.TryParse(File.ReadAllText(path),out v))return Math.Max(0,Math.Min(100,v));}
 catch(IOException){}catch(UnauthorizedAccessException){}
 return fallback;}
 string PanFile(int i){return Path.Combine(dir,"portrait-"+i+".txt");}
 void LoadPositions(){
 int old=ReadPan(panPath,50);
 for(int i=0;i<4;i++)positions[i]=ReadPan(PanFile(i),old);}
 
 string panPath{get{return Path.Combine(dir,"portrait.txt");}}
 W.Canvas layout;
 W.Grid source;
 double ratio;
 void ArrangeScreens(){
 if(layout==null)return;
 while(layout.Children.Count>1)layout.Children.RemoveAt(layout.Children.Count-1);
 var all=SystemInformation.VirtualScreen;
 foreach(var monitor in Screen.AllScreens){
 var b=monitor.Bounds;
 var panel=new W.Canvas{Width=b.Width,Height=b.Height,ClipToBounds=true};
 W.Canvas.SetLeft(panel,b.Left-all.Left);W.Canvas.SetTop(panel,b.Top-all.Top);
 double w=Math.Max(b.Width,b.Height*ratio),height=w/ratio;
 var pic=new System.Windows.Shapes.Rectangle{Width=w,Height=height,Fill=new M.VisualBrush(source){Stretch=M.Stretch.Fill}};
 W.Canvas.SetLeft(pic,(b.Width-w)*(b.Height>b.Width?positions[activePeriod]/100.0:.5));
 W.Canvas.SetTop(pic,(b.Height-height)/2);
 panel.Children.Add(pic);layout.Children.Add(panel);
 }}
 void Live(string file,bool animate=true){activePeriod=selected;
 EndLive();
 try{
 var h=Worker();Rectangle r;
 if(h==IntPtr.Zero||!GetClientRect(h,out r)||r.Width<1)throw new Exception("Windows не предоставила слой рабочего стола.");
 var param=new System.Windows.Interop.HwndSourceParameters("Mood Live",r.Width,r.Height);
 param.ParentWindow=h;param.WindowStyle=0x50000000;
 surface=new System.Windows.Interop.HwndSource(param);
 var grid=new W.Grid{ClipToBounds=true,Background=M.Brushes.Black};
 source=grid;grid.Width=1920;grid.Height=1080;ratio=16.0/9;
 var bounds=SystemInformation.VirtualScreen;
 layout=new W.Canvas{Width=bounds.Width,Height=bounds.Height,Background=M.Brushes.Black};
 layout.Children.Add(grid);surface.RootVisual=new W.Viewbox{Stretch=M.Stretch.Fill,Child=layout};
 ArrangeScreens();
 if(file!=null && Path.GetExtension(file).ToLowerInvariant()==".mp4"){
 var v=player=new W.MediaElement{LoadedBehavior=W.MediaState.Manual,IsMuted=true,Stretch=M.Stretch.UniformToFill};
 v.MediaOpened+=delegate{if(player!=v||v.NaturalVideoHeight==0)return;ratio=(double)v.NaturalVideoWidth/v.NaturalVideoHeight;grid.Width=1080*ratio;ArrangeScreens();info.Text="Видео • "+v.NaturalVideoWidth+" × "+v.NaturalVideoHeight+(running?"  /  Авто":"");};v.MediaEnded+=delegate{v.Position=TimeSpan.Zero;v.Play();};
 v.MediaFailed+=delegate{if(player==v)BeginInvoke(new Action(delegate{if(player==v){EndLive();info.Text="Не удалось открыть MP4. Попробуй H.264.";}}));};
 grid.Children.Add(v);v.Source=new Uri(file);v.Play();
 }else{
 var img=new System.Windows.Media.Imaging.BitmapImage();
 img.BeginInit();img.CacheOption=System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
 using(var ms=new MemoryStream()){
 if(file==null){using(var bg=Scene(selected,3840))bg.Save(ms,System.Drawing.Imaging.ImageFormat.Bmp);ms.Position=0;img.StreamSource=ms;}
 else img.UriSource=new Uri(file);
 img.EndInit();}
 ratio=(double)img.PixelWidth/img.PixelHeight;grid.Width=1080*ratio;ArrangeScreens();grid.Children.Add(new W.Image{Source=img,Stretch=M.Stretch.UniformToFill});
 if(file==null&&animate){
 var canvas=new W.Canvas{Width=1920,Height=1080,ClipToBounds=true};
 grid.Children.Add(new W.Viewbox{Child=canvas,Stretch=M.Stretch.UniformToFill});
 var rnd=new Random(42);
 for(int j=0;j<82;j++){
 int size=rnd.Next(3,10);
 var dot=new System.Windows.Shapes.Ellipse{Width=size,Height=size,Fill=M.Brushes.LightYellow,Opacity=.48};
 canvas.Children.Add(dot);W.Canvas.SetLeft(dot,rnd.Next(1920));
 var tr=new M.TranslateTransform();dot.RenderTransform=tr;
 var rise=new A.DoubleAnimation(1100,-20,TimeSpan.FromSeconds(rnd.Next(17,48))){RepeatBehavior=A.RepeatBehavior.Forever,BeginTime=TimeSpan.FromSeconds(-rnd.Next(45))};
 tr.BeginAnimation(M.TranslateTransform.YProperty,rise);
 tr.BeginAnimation(M.TranslateTransform.XProperty,new A.DoubleAnimation(-30,60,TimeSpan.FromSeconds(rnd.Next(3,9))){AutoReverse=true,RepeatBehavior=A.RepeatBehavior.Forever});
 dot.BeginAnimation(System.Windows.UIElement.OpacityProperty,new A.DoubleAnimation(.08,.75,TimeSpan.FromSeconds(1+rnd.NextDouble()*3)){AutoReverse=true,RepeatBehavior=A.RepeatBehavior.Forever});
 }}}
 info.Text=file==null?(animate?"Живая сцена  •  ":"Сцена  •  ")+tabs[selected].Text:(player==null?"Изображение установлено":"Открываю видео…");
 }catch(Exception e){EndLive();Stop();MessageBox.Show(e.Message);}}
 void Scan(){
 try{
 var files=new DirectoryInfo(downloads).GetFiles().Where(f=>new[]{".mp4",".jpg",".jpeg",".png"}.Contains(f.Extension.ToLowerInvariant())&&f.Length>0).OrderByDescending(f=>f.LastWriteTimeUtc).Select(f=>f.Name).ToArray();
 if(files.SequenceEqual(library.Items.Cast<string>()))return;
 var previous=library.SelectedItem;library.BeginUpdate();library.Items.Clear();library.Items.AddRange(files);if(files.Length>0)library.SelectedIndex=previous!=null&&files.Contains((string)previous)?Array.IndexOf(files,(string)previous):0;library.EndUpdate();
 }catch(IOException){}catch(UnauthorizedAccessException){}}
 void SavePan(){try{Directory.CreateDirectory(dir);File.WriteAllText(PanFile(selected),positions[selected].ToString());}catch(IOException){info.Text="Не удалось сохранить кадр";}catch(UnauthorizedAccessException){info.Text="Нет доступа к настройкам";}}
 void Extras(){
 Guid g=new Guid("374DE290-123F-4565-9164-39C4925E467B");IntPtr ptr;
 if(SHGetKnownFolderPath(ref g,0,IntPtr.Zero,out ptr)==0){downloads=Marshal.PtrToStringUni(ptr);Marshal.FreeCoTaskMem(ptr);}
 else downloads=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),"Downloads");
 B("▶ Встроенная сцена",24,478,222,delegate{Stop();last=-1;Live(null);});
 B("Открыть MotionBGs ↗",254,478,250,delegate{System.Diagnostics.Process.Start("https://motionbgs.com/");});
 L("Загрузки   /   MP4, JPG, PNG",535,10).ForeColor=mint;
 library=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Bounds=new Rectangle(24,574,326,32),DropDownWidth=480};Controls.Add(library);
 B("Сейчас",358,567,146,delegate{if(library.SelectedItem==null){info.Text="Скачай обои в папку «Загрузки»";return;}Stop();last=-1;Live(Path.Combine(downloads,(string)library.SelectedItem));});
 var scan=new Timer{Interval=3000};scan.Tick+=delegate{if(WindowState!=FormWindowState.Minimized&&!library.DroppedDown)Scan();};Activated+=delegate{Scan();};Scan();scan.Start();
 FormClosed+=delegate{scan.Dispose();EndLive();};}
}



