using System;
using System.Drawing;
using System.Drawing.Text;
using System.IO;

// Smooth title type. The font files ship beside the game and load privately.
static class TitleType {
    static PrivateFontCollection fonts;
    static FontFamily titleFamily,bodyFamily;
    static bool tried;
    public static void Ensure(){
        if(tried)return;
        tried=true;
        try{
            fonts=new PrivateFontCollection();
            string light=Path.Combine("fonts","CormorantGaramond-Light.ttf");
            string regular=Path.Combine("fonts","CormorantGaramond-Regular.ttf");
            if(File.Exists(light))fonts.AddFontFile(light);
            if(File.Exists(regular))fonts.AddFontFile(regular);
            if(fonts.Families.Length>0){
                titleFamily=fonts.Families[0];
                bodyFamily=fonts.Families[fonts.Families.Length-1];
            }
        }catch(Exception){
            titleFamily=null;bodyFamily=null;
        }
        if(titleFamily==null)titleFamily=FontFamily.GenericSerif;
        if(bodyFamily==null)bodyFamily=FontFamily.GenericSerif;
    }
    public static Font Title(float px){
        Ensure();
        return new Font(titleFamily,px,FontStyle.Regular,GraphicsUnit.Pixel);
    }
    public static Font Body(float px){
        Ensure();
        return new Font(bodyFamily,px,FontStyle.Regular,GraphicsUnit.Pixel);
    }
    public static void Draw(Graphics g,string text,Font font,Color color,float x,float y){
        if(text==null)text="";
        using(var brush=new SolidBrush(color))
            g.DrawString(text,font,brush,x,y,StringFormat.GenericTypographic);
    }
    public static SizeF Measure(Graphics g,string text,Font font){
        if(text==null)text="";
        return g.MeasureString(text,font,int.MaxValue,StringFormat.GenericTypographic);
    }
}
