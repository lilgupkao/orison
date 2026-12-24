using System;
using System.IO;

sealed partial class World {
    // Palms, acacias, red trees and cacti on Ochre Divide. Loaded after every
    // placement rule has run, so they never move mines, lanes or saved records.
    void LoadPlants(){
        if(!File.Exists("art/ochre_plants.txt")||!File.Exists("art/plants/cactus.png"))return;
        Add("plants/cactus",64,96,1,4,32,88);
        foreach(string line in File.ReadLines("art/ochre_plants.txt")){
            string[] a=line.Split(new[]{' ','\t'},StringSplitOptions.RemoveEmptyEntries);
            if(a.Length<4||a[0].StartsWith("#"))continue;
            int x=int.Parse(a[1]),y=int.Parse(a[2]);
            // Patrols and ore beds move between journeys: leave their ground bare.
            if(missions.Exists(g=>Math.Abs(g.x-x)<116&&Math.Abs(g.y-y)<64))continue;
            if(scouts.Exists(g=>Math.Abs(g.x-x)<116&&Math.Abs(g.y-y)<64))continue;
            if(mines.Exists(m=>Math.Abs(m.X-x)<24&&Math.Abs(m.Y-y)<16))continue;
            var o=Place(a[0],x,y,int.Parse(a[3]));
            o.Radius=a[0]=="cactus"?6:7;solid.Add(o);
        }
    }
}
